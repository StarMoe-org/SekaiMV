using System;
using System.Collections;
using System.IO;
using CP;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai
{
	public class AssetBundleDownloadHandler : global::UnityEngine.Networking.DownloadHandlerScript
	{
		public enum WriteStatus
		{
			None,
			Writting,
			Succcess,
			Error
		}

		public AssetBundleManager.DownloadResultCode ResultCode;

		private global::System.IO.FileStream fs;

		private int offset;

		private int length;

		private WriteStatus status;

		public float Progress => GetProgress();

		public WriteStatus Status => status;

		public AssetBundleDownloadHandler(string path, byte[] buffer, int fileSize)
			: base(buffer)
		{
			ResultCode = AssetBundleManager.DownloadResultCode.None;
			status = WriteStatus.None;
			fs = new global::System.IO.FileStream(path, global::System.IO.FileMode.Create, global::System.IO.FileAccess.Write);
			length = fileSize;
		}

		protected override bool ReceiveData(byte[] data, int dataLength)
		{
			global::System.IO.FileStream fileStream = fs;
			if (fileStream != null)
			{
				status = WriteStatus.Writting;
				try
				{
					fileStream.Write(data, 0, dataLength);
				}
				catch (global::System.Exception ex)
				{
					global::CP.LogUtility.LogException(ex);
					status = WriteStatus.Error;
					ResultCode = ((!ex.Message.Contains("Disk full")) ? AssetBundleManager.DownloadResultCode.ExceptionError : AssetBundleManager.DownloadResultCode.StorageError);
					return false;
				}
				offset += dataLength;
				return true;
			}
			status = WriteStatus.Error;
			ResultCode = AssetBundleManager.DownloadResultCode.DownloadError;
			return false;
		}

		protected override void CompleteContent()
		{
			// ReSekai: the browser build calls this a second time after Close(); nothing is left to finish then.
			if (fs == null)
			{
				return;
			}
			fs.Flush();
			fs.Close();
			fs = null;
			status = WriteStatus.Succcess;
		}

		protected override void ReceiveContentLength(int contentLength)
		{
			length = contentLength;
		}

		protected override float GetProgress()
		{
			int num = length;
			if (num != 0)
			{
				float num2 = (float)offset / (float)num;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))));
			}
			return 0f;
		}

		public global::System.Collections.IEnumerator WaitComplete()
		{
			float time = 0f;
			while (true)
			{
				if ((uint)status >> 1 << 1 == 2)
				{
					yield break;
				}
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= 5f)
				{
					break;
				}
				yield return null;
			}
			status = WriteStatus.Error;
			global::CP.LogUtility.LogError("[AssetBundleDownloadHandler.WaitComplete]Timeout");
			ResultCode = AssetBundleManager.DownloadResultCode.DownloadError;
		}

		public void Close()
		{
			global::System.IO.FileStream fileStream = fs;
			if (fileStream != null)
			{
				fileStream.Close();
				fs = null;
			}
		}

		public void Abort()
		{
			status = WriteStatus.Error;
			ResultCode = AssetBundleManager.DownloadResultCode.DownloadError;
			Close();
		}
	}
}
