using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using Sekai;
using UnityEngine;
using UnityEngine.Networking;

namespace CP
{
	public class UnityWebRequestClient : global::System.IDisposable
	{
		private const float TIMEOUT_SECOND = 60f;

		private global::UnityEngine.Networking.UnityWebRequest www;

		public HttpResult ResultInfo { get; private set; }

		public bool SuppressErrorLog { get; set; }

		public string ResponseText => www.downloadHandler.text;

		public global::UnityEngine.Texture2D ResponseTexture => ((global::UnityEngine.Networking.DownloadHandlerTexture)www.downloadHandler).texture;

		public byte[] ResponseBytes => www.downloadHandler.data;

		public ulong DownloadedBytes => www.downloadedBytes;

		public global::System.Collections.Generic.Dictionary<string, string> ResponseHeaders => www.GetResponseHeaders();

		public float Progress
		{
			get
			{
				if (!www.isHttpError)
				{
					if (www.isNetworkError)
					{
						return 0f;
					}
					return www.downloadProgress;
				}
				return 0f;
			}
		}

		public void AddRequestHeader(string key, string value)
		{
			www.SetRequestHeader(key, value);
		}

		public void SetRequestHeaders(global::System.Collections.Generic.Dictionary<string, string> headers)
		{
			if (headers == null)
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<string, string> header in headers)
			{
				string value;
				if (header.Value != null)
				{
					value = header.Value;
				}
				else
				{
					value = string.Empty;
					object[] array = new object[1];
					if (header.Key != null && !(header.Key is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = header.Key;
					LogUtility.LogError("リクエストヘッダがnullです", array);
				}
				www.SetRequestHeader(header.Key, value);
			}
		}

		public void Get(string url, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "GET", null, headers);
		}

		public void Get(string url, global::UnityEngine.Networking.DownloadHandler downloadHandler)
		{
			SetUpRequest(url, "GET", null, downloadHandler);
		}

		public void Get(string url, global::UnityEngine.Networking.DownloadHandler downloadHandler, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "GET", null, downloadHandler, headers);
		}

		public void Post(string url, byte[] requestBody, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "POST", new global::UnityEngine.Networking.UploadHandlerRaw(requestBody), headers);
		}

		public void Put(string url, byte[] requestBody, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "PUT", new global::UnityEngine.Networking.UploadHandlerRaw(requestBody), headers);
		}

		public void Patch(string url, byte[] requestBody, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "PATCH", new global::UnityEngine.Networking.UploadHandlerRaw(requestBody), headers);
		}

		public void Delete(string url, byte[] requestBody, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			SetUpRequest(url, "DELETE", new global::UnityEngine.Networking.UploadHandlerRaw(requestBody), headers);
		}

		public void SetUpRequest(string url, string method, global::UnityEngine.Networking.UploadHandler uploadHandler, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			if (ResultInfo == null)
			{
				ResultInfo = new HttpResult();
			}
			www = new global::UnityEngine.Networking.UnityWebRequest(url);
			www.method = method;
			www.downloadHandler = new global::UnityEngine.Networking.DownloadHandlerBuffer();
			www.uploadHandler = uploadHandler;
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
			unityWebRequest.disposeDownloadHandlerOnDispose = true;
			unityWebRequest.disposeUploadHandlerOnDispose = true;
			unityWebRequest.chunkedTransfer = false;
			SetRequestHeaders(headers);
		}

		public void SetUpRequest(string url, string method, global::UnityEngine.Networking.UploadHandler uploadHandler, global::UnityEngine.Networking.DownloadHandler downloadHandler, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			if (ResultInfo == null)
			{
				ResultInfo = new HttpResult();
			}
			www = new global::UnityEngine.Networking.UnityWebRequest(url);
			www.method = method;
			www.downloadHandler = downloadHandler;
			www.uploadHandler = uploadHandler;
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
			unityWebRequest.disposeDownloadHandlerOnDispose = true;
			unityWebRequest.disposeUploadHandlerOnDispose = true;
			unityWebRequest.chunkedTransfer = false;
			SetRequestHeaders(headers);
		}

		public void SetRequestBody(byte[] requestBody)
		{
			www.uploadHandler = new global::UnityEngine.Networking.UploadHandlerRaw(requestBody);
		}

		public void SetCertificateHandler(global::UnityEngine.Networking.CertificateHandler handler)
		{
			www.certificateHandler = handler;
		}

		public void SendRequest()
		{
			www.timeout = 0;
			www.SendWebRequest();
		}

		public global::System.Collections.IEnumerator WaitForResponse(global::System.Action<global::CP.UnityWebRequestClient> onProgress = null)
		{
			float timeoutSec = 0f;
			float beforeProgress = 0f;
			while (true)
			{
				if (www.isDone)
				{
					ParseStatusCode();
					if (www.isNetworkError)
					{
						try
						{
							LogUtility.LogError("Failure:" + www.downloadHandler.text + " code:" + ResultInfo.StatusCode);
						}
						catch (global::System.Exception ex)
						{
							LogUtility.LogError(ex.Message);
						}
					}
					global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
					ResultInfo.SetErrorMessage(unityWebRequest.error);
					onProgress?.Invoke(this);
					yield break;
				}
				if (beforeProgress == www.downloadProgress)
				{
					float num = timeoutSec;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					timeoutSec = num + deltaTime;
					if (num + deltaTime >= 60f)
					{
						break;
					}
					yield return null;
				}
				else
				{
					onProgress?.Invoke(this);
					beforeProgress = www.downloadProgress;
					timeoutSec = 0f;
					yield return null;
				}
			}
			ResultInfo.SetStatus(HttpResult.Status.Timeout);
			LogUtility.LogError("[UnityWebRequest WaitForResponse Timeout]");
		}

		public global::System.Collections.IEnumerator WaitForResponseForAssetBundle(global::System.Action<global::CP.UnityWebRequestClient, float> onProgress = null)
		{
			float timeoutSec = 0f;
			float beforeProgress = 0f;
			float progress = 0f;
			global::UnityEngine.Networking.DownloadHandler downloadHandler = www.downloadHandler;
			global::Sekai.AssetBundleDownloadHandler downloadHandler2;
			if (downloadHandler != null)
			{
				downloadHandler2 = downloadHandler as global::Sekai.AssetBundleDownloadHandler;
				if (downloadHandler is global::Sekai.AssetBundleDownloadHandler)
				{
				}
			}
			else
			{
				downloadHandler2 = null;
			}
			while (true)
			{
				if (www.isDone)
				{
					ParseStatusCode();
					if (www.isNetworkError)
					{
						LogUtility.LogError("Failure:" + www.downloadHandler.text + " code:" + ResultInfo.StatusCode);
					}
					global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
					ResultInfo.SetErrorMessage(unityWebRequest.error);
					onProgress?.Invoke(this, progress);
					yield break;
				}
				float num = downloadHandler2?.Progress ?? www.downloadProgress;
				float num2 = beforeProgress;
				progress = num;
				if (num2 == num)
				{
					float num3 = timeoutSec;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					timeoutSec = num3 + deltaTime;
					if (num3 + deltaTime >= 60f)
					{
						break;
					}
					yield return null;
				}
				else if (onProgress == null)
				{
					beforeProgress = num;
					timeoutSec = 0f;
					yield return null;
				}
				else
				{
					onProgress(this, num);
					beforeProgress = progress;
					timeoutSec = 0f;
					yield return null;
				}
			}
			ResultInfo.SetStatus(HttpResult.Status.Timeout);
			LogUtility.LogError("[UnityWebRequest WaitForResponse Timeout]");
		}

		public void WaitForResponseSync(int timeOutSec)
		{
			global::System.DateTime now = global::System.DateTime.Now;
			float num = 0f;
			while (!www.isDone)
			{
				if (num == www.downloadProgress)
				{
					if ((global::System.DateTime.Now - now).Seconds >= timeOutSec)
					{
						ResultInfo.SetStatus(HttpResult.Status.Timeout);
						if (!SuppressErrorLog)
						{
							LogUtility.LogError("[WWW WaitForResponse Timeout]");
						}
						return;
					}
				}
				else
				{
					num = www.downloadProgress;
				}
			}
			ParseStatusCode();
			if (www.isHttpError && !SuppressErrorLog)
			{
				LogUtility.LogError("Failure HttpError:" + www.error);
			}
			if (www.isNetworkError && !SuppressErrorLog)
			{
				LogUtility.LogError("Failure NetworkError:" + www.error);
			}
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
			ResultInfo.SetErrorMessage(unityWebRequest.error);
		}

		private void ParseStatusCode()
		{
			if (www.url.StartsWith("file:") && string.IsNullOrEmpty(www.error))
			{
				ResultInfo.SetStatus(HttpResult.Status.Success);
				return;
			}
			ResultInfo.SetStatus(HttpResult.Status.Exception);
			long responseCode = www.responseCode;
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
			ResultInfo.SetHttpStatus((int)(responseCode & 0xFFFFFFFFL), unityWebRequest.error);
		}

		public void Reset()
		{
			Close();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			www?.Dispose();
			www = null;
			ResultInfo = null;
		}

		public void Dispose()
		{
			Close();
		}

		public void CloseDownloadHandler()
		{
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = www;
			if (unityWebRequest != null && unityWebRequest.downloadHandler != null)
			{
				www.downloadHandler.Dispose();
			}
		}
	}
}
