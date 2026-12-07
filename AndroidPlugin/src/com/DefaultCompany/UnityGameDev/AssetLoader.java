package com.DefaultCompany.UnityGameDev;

import android.content.res.AssetManager;
import android.util.Log;

import java.io.ByteArrayOutputStream;
import java.io.Closeable;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.util.ArrayList;
import java.util.List;

/**
 * Android 资源加载器,对应 C# 侧 AndroidAssetLoader.cs。
 *
 * 分两类 API:
 * 1. 实例方法: 读取 APK 内 StreamingAssets(即 assets/ 目录),C# 通过
 *    Call<T>("方法名") 调用;
 * 2. 静态方法: 操作 persistentDataPath(普通文件系统),C# 通过
 *    CallStatic<T>("方法名") 调用。
 *
 * 路径约定(与 C# 侧严格对齐):
 * - loadAsset/copyAssetToPersistentPath 的 sourcePath: 相对 assets/ 的路径,
 *   如 "Android/FileList";
 * - startFindAssets 返回: 相对 assets/ 的路径列表;
 * - startFindAssetsFolder 返回: 相对 assets/ 的文件夹路径列表;
 * - 所有 *File/*Files/*Folders 静态方法: 传入/返回绝对路径
 *   (/data/user/0/<包名>/files/...);
 * - patterns: 空格分隔的后缀过滤器,如 "*.bytes *.json",匹配规则为
 *   fileName.endsWith(pattern),与 C# 侧 endWith() 保持一致;空串表示不过滤。
 */
public class AssetLoader
{
	private static final String TAG = "AssetLoader";
	private static AssetManager mAssetManager;   // MainActivity 的 AssetManager
	private static AssetLoader mInstance;        // 返回给 C# 的单例

	/** C# initJava 时调用: 传入 MainActivity.getAssets() 的 AssetManager */
	public static AssetLoader getAssetLoader(AssetManager assetManager)
	{
		mAssetManager = assetManager;
		if (mInstance == null)
		{
			mInstance = new AssetLoader();
		}
		return mInstance;
	}

	//------------------------------------------------------------------------------------------------------------------------------
	// 以下为实例方法: assets/ 内文件操作(路径相对于 assets/ 根目录)

	/** 读取 assets 内文件的字节流 */
	public byte[] loadAsset(String path, boolean errorIfNull)
	{
		InputStream is = null;
		try
		{
			is = mAssetManager.open(path);
			ByteArrayOutputStream bos = new ByteArrayOutputStream();
			byte[] buffer = new byte[8192];
			int count;
			while ((count = is.read(buffer)) > 0)
			{
				bos.write(buffer, 0, count);
			}
			return bos.toByteArray();
		}
		catch (Exception e)
		{
			if (errorIfNull)
			{
				Log.e(TAG, "loadAsset failed: " + path, e);
			}
			return null;
		}
		finally
		{
			closeQuietly(is);
		}
	}

	/** 读取 assets 内文本文件(UTF-8) */
	public String loadTxtAsset(String path, boolean errorIfNull)
	{
		byte[] bytes = loadAsset(path, errorIfNull);
		return bytes != null ? new String(bytes, StandardCharsets.UTF_8) : null;
	}

	/** assets 内文件是否存在 */
	public boolean isAssetExist(String path)
	{
		InputStream is = null;
		try
		{
			is = mAssetManager.open(path);
			return true;
		}
		catch (Exception e)
		{
			return false;
		}
		finally
		{
			closeQuietly(is);
		}
	}

	/** 递归/非递归查找 assets 内文件,返回相对 assets/ 的路径列表 */
	public List<String> startFindAssets(String path, String patterns, boolean recursive)
	{
		List<String> result = new ArrayList<String>();
		try
		{
			findAssetsInternal(path, result, splitPatterns(patterns), recursive);
		}
		catch (Exception e)
		{
			Log.e(TAG, "startFindAssets failed: " + path, e);
		}
		return result;
	}

	/** 递归/非递归查找 assets 内文件夹,返回相对 assets/ 的文件夹路径列表 */
	public List<String> startFindAssetsFolder(String path, boolean recursive)
	{
		List<String> result = new ArrayList<String>();
		try
		{
			collectAssetFolders(path, result, recursive);
		}
		catch (Exception e)
		{
			Log.e(TAG, "startFindAssetsFolder failed: " + path, e);
		}
		return result;
	}

	/** 将 assets 内文件拷贝到 persistentDataPath,C# 侧保证 destPath 以 F_PERSISTENT_DATA_PATH 开头 */
	public void copyAssetToPersistentPath(String sourcePath, String destPath, boolean errorIfNull)
	{
		InputStream is = null;
		OutputStream os = null;
		try
		{
			is = mAssetManager.open(sourcePath);
			File dest = new File(destPath);
			File parent = dest.getParentFile();
			if (parent != null && !parent.exists())
			{
				parent.mkdirs();
			}
			os = new FileOutputStream(dest);
			byte[] buffer = new byte[8192];
			int count;
			while ((count = is.read(buffer)) > 0)
			{
				os.write(buffer, 0, count);
			}
		}
		catch (Exception e)
		{
			if (errorIfNull)
			{
				Log.e(TAG, "copyAssetToPersistentPath failed: " + sourcePath + " -> " + destPath, e);
			}
		}
		finally
		{
			closeQuietly(is);
			closeQuietly(os);
		}
	}

	//------------------------------------------------------------------------------------------------------------------------------
	// 以下为静态方法: persistentDataPath 普通文件系统操作(路径为绝对路径)

	/** 读取绝对路径文件的字节流 */
	public static byte[] loadFile(String path, boolean errorIfNull)
	{
		FileInputStream fis = null;
		try
		{
			fis = new FileInputStream(path);
			ByteArrayOutputStream bos = new ByteArrayOutputStream();
			byte[] buffer = new byte[8192];
			int count;
			while ((count = fis.read(buffer)) > 0)
			{
				bos.write(buffer, 0, count);
			}
			return bos.toByteArray();
		}
		catch (Exception e)
		{
			if (errorIfNull)
			{
				Log.e(TAG, "loadFile failed: " + path, e);
			}
			return null;
		}
		finally
		{
			closeQuietly(fis);
		}
	}

	/** 读取绝对路径文本文件(UTF-8) */
	public static String loadTxtFile(String path, boolean errorIfNull)
	{
		byte[] bytes = loadFile(path, errorIfNull);
		return bytes != null ? new String(bytes, StandardCharsets.UTF_8) : null;
	}

	/** 写字节流到绝对路径,writeCount 为实际写入字节数,appendData 为追加模式 */
	public static void writeFile(String path, byte[] buffer, int writeCount, boolean appendData)
	{
		FileOutputStream fos = null;
		try
		{
			File file = new File(path);
			File parent = file.getParentFile();
			if (parent != null && !parent.exists())
			{
				parent.mkdirs();
			}
			fos = new FileOutputStream(file, appendData);
			fos.write(buffer, 0, writeCount);
		}
		catch (Exception e)
		{
			Log.e(TAG, "writeFile failed: " + path, e);
		}
		finally
		{
			closeQuietly(fos);
		}
	}

	/** 写文本到绝对路径(UTF-8),appendData 为追加模式 */
	public static void writeTxtFile(String path, String content, boolean appendData)
	{
		byte[] bytes = content != null ? content.getBytes(StandardCharsets.UTF_8) : new byte[0];
		writeFile(path, bytes, bytes.length, appendData);
	}

	/** 删除绝对路径文件 */
	public static boolean deleteFile(String path)
	{
		try
		{
			return new File(path).delete();
		}
		catch (Exception e)
		{
			Log.e(TAG, "deleteFile failed: " + path, e);
			return false;
		}
	}

	/** 绝对路径文件夹是否存在 */
	public static boolean isDirExist(String path)
	{
		File file = new File(path);
		return file.exists() && file.isDirectory();
	}

	/** 绝对路径文件是否存在 */
	public static boolean isFileExist(String path)
	{
		File file = new File(path);
		return file.exists() && file.isFile();
	}

	/** 绝对路径文件大小,不存在返回 0 */
	public static int getFileSize(String path)
	{
		try
		{
			return (int)new File(path).length();
		}
		catch (Exception e)
		{
			return 0;
		}
	}

	/** 递归/非递归查找普通文件系统文件,返回绝对路径列表 */
	public static List<String> startFindFiles(String path, String patterns, boolean recursive)
	{
		List<String> result = new ArrayList<String>();
		try
		{
			findFilesInternal(new File(path), result, splitPatterns(patterns), recursive);
		}
		catch (Exception e)
		{
			Log.e(TAG, "startFindFiles failed: " + path, e);
		}
		return result;
	}

	/** 递归/非递归查找普通文件系统文件夹,返回绝对路径列表 */
	public static List<String> startFindFolders(String path, boolean recursive)
	{
		List<String> result = new ArrayList<String>();
		try
		{
			collectFolders(new File(path), result, recursive);
		}
		catch (Exception e)
		{
			Log.e(TAG, "startFindFolders failed: " + path, e);
		}
		return result;
	}

	/** 递归创建目录 */
	public static void createDirectoryRecursive(String path)
	{
		try
		{
			new File(path).mkdirs();
		}
		catch (Exception e)
		{
			Log.e(TAG, "createDirectoryRecursive failed: " + path, e);
		}
	}

	/** 递归删除文件夹(含所有子内容) */
	public static boolean deleteDirectory(String path)
	{
		try
		{
			return deleteRecursive(new File(path));
		}
		catch (Exception e)
		{
			Log.e(TAG, "deleteDirectory failed: " + path, e);
			return false;
		}
	}

	/** 计算绝对路径文件的 MD5(小写十六进制) */
	public static String generateMD5(String path)
	{
		InputStream is = null;
		try
		{
			MessageDigest md = MessageDigest.getInstance("MD5");
			is = new FileInputStream(path);
			byte[] buffer = new byte[8192];
			int count;
			while ((count = is.read(buffer)) > 0)
			{
				md.update(buffer, 0, count);
			}
			StringBuilder sb = new StringBuilder();
			for (byte b : md.digest())
			{
				sb.append(Character.forDigit((b >> 4) & 0xF, 16));
				sb.append(Character.forDigit(b & 0xF, 16));
			}
			return sb.toString();
		}
		catch (Exception e)
		{
			Log.e(TAG, "generateMD5 failed: " + path, e);
			return null;
		}
		finally
		{
			closeQuietly(is);
		}
	}

	// Java List 辅助: C# 的 javaListToList 通过这两个静态方法遍历返回的列表

	/** 获取 C# 传回的 List 对象的大小 */
	public static int getListSize(Object listObject)
	{
		return listObject instanceof List ? ((List<?>)listObject).size() : 0;
	}

	/** 获取 C# 传回的 List 对象指定下标的元素(转 String) */
	public static String getListElement(Object listObject, int index)
	{
		if (!(listObject instanceof List))
		{
			return null;
		}
		Object element = ((List<?>)listObject).get(index);
		return element != null ? element.toString() : null;
	}

	//------------------------------------------------------------------------------------------------------------------------------
	// 内部工具

	/** 判断 assets 内路径是否为文件夹: 尝试 list,能列出内容即文件夹 */
	private boolean isAssetFolder(String path)
	{
		try
		{
			return mAssetManager.list(path) != null && !isAssetFile(path);
		}
		catch (Exception e)
		{
			return false;
		}
	}

	/** 判断 assets 内路径是否为文件: open 成功即文件 */
	private boolean isAssetFile(String path)
	{
		InputStream is = null;
		try
		{
			is = mAssetManager.open(path);
			return true;
		}
		catch (Exception e)
		{
			return false;
		}
		finally
		{
			closeQuietly(is);
		}
	}

	private void findAssetsInternal(String path, List<String> result, String[] patterns, boolean recursive) throws Exception
	{
		String[] children = mAssetManager.list(path);
		if (children == null)
		{
			return;
		}
		for (String name : children)
		{
			String child = path.isEmpty() ? name : path + "/" + name;
			if (isAssetFolder(child))
			{
				if (recursive)
				{
					findAssetsInternal(child, result, patterns, recursive);
				}
			}
			else if (matchPatterns(name, patterns))
			{
				result.add(child);
			}
		}
	}

	private void collectAssetFolders(String path, List<String> result, boolean recursive) throws Exception
	{
		String[] children = mAssetManager.list(path);
		if (children == null)
		{
			return;
		}
		for (String name : children)
		{
			String child = path.isEmpty() ? name : path + "/" + name;
			if (isAssetFolder(child))
			{
				result.add(child);
				if (recursive)
				{
					collectAssetFolders(child, result, recursive);
				}
			}
		}
	}

	private static void findFilesInternal(File folder, List<String> result, String[] patterns, boolean recursive)
	{
		File[] children = folder.listFiles();
		if (children == null)
		{
			return;
		}
		for (File child : children)
		{
			if (child.isDirectory())
			{
				if (recursive)
				{
					findFilesInternal(child, result, patterns, recursive);
				}
			}
			else if (matchPatterns(child.getName(), patterns))
			{
				result.add(child.getAbsolutePath());
			}
		}
	}

	private static void collectFolders(File folder, List<String> result, boolean recursive)
	{
		File[] children = folder.listFiles();
		if (children == null)
		{
			return;
		}
		for (File child : children)
		{
			if (child.isDirectory())
			{
				result.add(child.getAbsolutePath());
				if (recursive)
				{
					collectFolders(child, result, recursive);
				}
			}
		}
	}

	private static boolean deleteRecursive(File file)
	{
		if (file.isDirectory())
		{
			File[] children = file.listFiles();
			if (children != null)
			{
				for (File child : children)
				{
					deleteRecursive(child);
				}
			}
		}
		return file.delete();
	}

	/** 拆分空格分隔的后缀过滤器 */
	private static String[] splitPatterns(String patterns)
	{
		if (patterns == null || patterns.trim().isEmpty())
		{
			return new String[0];
		}
		return patterns.trim().split("\\s+");
	}

	/** 后缀匹配: 与 C# 侧 endWith(fileName, pattern) 一致,任一匹配即通过;无 pattern 则全部通过 */
	private static boolean matchPatterns(String fileName, String[] patterns)
	{
		if (patterns.length == 0)
		{
			return true;
		}
		for (String pattern : patterns)
		{
			if (fileName.endsWith(pattern))
			{
				return true;
			}
		}
		return false;
	}

	private static void closeQuietly(Closeable closeable)
	{
		if (closeable != null)
		{
			try
			{
				closeable.close();
			}
			catch (Exception ignored)
			{
			}
		}
	}
}
