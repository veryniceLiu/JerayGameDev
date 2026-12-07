using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

// 本地文件夹版对象存储:把"远端资源服"直接映射到本地目录。
// 上传/删除/列举/读取都变成对本地目录的读写,HTTP访问由静态资源服(127.0.0.1:200,根目录E:/GameResCDN)提供。
// 仅用于本地或内网调试,不依赖华为云OBS/七牛云的签名与列举接口。
public class LocalFolderStorageSystem : IObjectStorageSystem
{
    // 资源服地址:需与运行时 LaunchSceneConfig.RESOURCE_SERVER_URL 保持一致
    public const string DEFAULT_SERVER_URL = "http://127.0.0.1:200/";
    // 静态服务器的本地根目录:需与 MyWebServer 的 server.ini 中 serverpath 保持一致
    public const string DEFAULT_LOCAL_ROOT = "E:/GameResCDN/";

    private static LocalFolderStorageSystem mInstance;
    public static LocalFolderStorageSystem get() { return mInstance ??= new LocalFolderStorageSystem(); }

    protected string mURL;
    protected string mLocalRoot;

    public void init(string url, string localRoot, string accessKey, string secureKey)
    {
        mURL = url;
        string root = string.IsNullOrEmpty(localRoot) ? DEFAULT_LOCAL_ROOT : localRoot;
        root = root.Replace('\\', '/');
        mLocalRoot = root.EndsWith("/", StringComparison.Ordinal) ? root : root + "/";
    }

    public string getLocalRoot() { return mLocalRoot; }
    public string getURL() { return mURL; }

    // remotePath 形如 MyFramework/Assets_Test_Windows/0.1.1/xxx.unity3d
    protected string toFullPath(string remotePath)
    {
        if (string.IsNullOrEmpty(remotePath))
        {
            return mLocalRoot;
        }
        return mLocalRoot + remotePath.Replace('\\', '/').TrimStart('/');
    }

    // 上传:把本地文件复制到"远端"目录,返回 2xx 表示成功(PlatformBase.uploadSingleFile 以此判断)
    public HttpStatusCode upload(string localFullPath, string remotePath, bool noCache)
    {
        if (string.IsNullOrEmpty(localFullPath) || string.IsNullOrEmpty(remotePath) || !File.Exists(localFullPath))
        {
            return HttpStatusCode.NotFound;
        }
        string dest = toFullPath(remotePath);
        string dir = Path.GetDirectoryName(dest);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.Copy(localFullPath, dest, true);
        return HttpStatusCode.OK;
    }

    // 删除"远端"文件
    public bool delete(string remotePath)
    {
        if (string.IsNullOrEmpty(remotePath))
        {
            return false;
        }
        string path = toFullPath(remotePath);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        return true;
    }

    // 列举"远端"目录下所有文件,key 为相对 remotePath 的路径,MD5 用小写格式(与 FileList 一致)
    public Dictionary<string, GameFileInfo> getFileList(string remotePath)
    {
        Dictionary<string, GameFileInfo> fileMap = new();
        if (string.IsNullOrEmpty(remotePath))
        {
            return fileMap;
        }
        string dir = toFullPath(remotePath);
        if (!Directory.Exists(dir))
        {
            return fileMap;
        }
        foreach (string file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
        {
            string name = Path.GetFileName(file);
            if (name.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) ||
                name.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            string relative = file.Substring(dir.Length).Replace('\\', '/').TrimStart('/');
            fileMap[relative] = new GameFileInfo
            {
                mFileName = relative,
                mFileSize = new FileInfo(file).Length,
                mMD5 = EditorFileUtility.generateFileMD5(file, false)
            };
        }
        return fileMap;
    }

    // 读取"远端"文本文件,用于获取版本号
    public string downloadTxt(string remotePath)
    {
        string path = toFullPath(remotePath);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    // 本地静态服无需 CDN 刷新
    public bool refreshCDN(string remotePath) { return true; }
}
