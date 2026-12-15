using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Sekai.Core;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai
{
	public class APICore<A, B> : APICoreParam
	{
		public delegate void OnAPIEventHandler(APICore<A, B> apiCore);

		private const int HTTP_STATUS_SUCCESS = 200;

		private const int HTTP_STATUS_CODE_NO_CONENT = 204;

		private const int HTTP_STATUS_CODE_BAD_REQUEST = 400;

		private const int HTTP_STATUS_CODE_FORBIDDEN = 403;

		private const int HTTP_STATUS_CODE_CONFLICT = 409;

		private const int HTTP_STATUS_CODE_REQUIRED_UPDATE = 426;

		private const int HTTP_STATUS_CODE_SERVICE_UNAVAILABLE = 503;

		private const int HTTP_STATUS_CODE_RULE_AGREEMENT = 406;

		public const string ERROR_CODE_MODULE_MAINTENANCE = "under_module_maintenance";

		private A request;

		private B response;

		private global::UnityEngine.Networking.CertificateHandler certificateHandler;

		public A Request => request;

		public B Response => response;

		public global::CP.UnityWebRequestClient HttpInfo => http;

		public event OnAPIEventHandler OnAPICompleted;

		public event OnAPIEventHandler OnAPICallBackReponse;

		public event OnAPIEventHandler OnAPIPrepareReponse;

		public event OnAPIEventHandler OnAPIPreProcess;

		public APICore(string api, Method method, A request)
			: base(api, method)
		{
			this.request = request;
			http = new global::CP.UnityWebRequestClient();
			convertedErrorResponse = null;
			certificateHandler = null;
		}

		public void ResetStatus()
		{
			global::CP.UnityWebRequestClient unityWebRequestClient = http;
			currentState = APIState.Ready;
			currentAppState = AppState.OK;
			unityWebRequestClient.Reset();
		}

		public void SetCertificateHandler(global::UnityEngine.Networking.CertificateHandler certificateHandler)
		{
			this.certificateHandler = certificateHandler;
		}

		public void OverwriteResponse(string url, B response, APIState resultState, global::CP.HttpResult.Status httpState)
		{
			this.response = response;
			result = new APIResult(resultState, null);
			currentState = resultState;
			http = new global::CP.UnityWebRequestClient();
			http.Get(url);
			http.ResultInfo.SetStatus(httpState);
		}

		public global::System.Collections.IEnumerator SendRequest(global::UnityEngine.MonoBehaviour parentObj, bool isUnarchive)
		{
			ClientErrorResponse clientErrorResponse;
			try
			{
				this.OnAPIPreProcess?.Invoke(this);
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Content-Type", "application/octet-stream");
				dictionary.Add("Accept", "application/octet-stream");
				if (!string.IsNullOrEmpty(global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SessionToken))
				{
					dictionary.Add("X-Session-Token", global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SessionToken);
				}
				dictionary.Add("X-Install-Id", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.InstallId);
				dictionary.Add("X-App-Version", EnvironmentConfig.ClientVersionAPI);
				dictionary.Add("X-App-Hash", EnvironmentConfig.ClientAppHash);
				if (!string.IsNullOrEmpty(EnvironmentConfig.VersionData.DataVersion))
				{
					dictionary.Add("X-Data-Version", EnvironmentConfig.VersionData.DataVersion);
				}
				if (!string.IsNullOrEmpty(EnvironmentConfig.VersionData.AssetVersion))
				{
					dictionary.Add("X-Asset-Version", EnvironmentConfig.VersionData.AssetVersion);
				}
				dictionary.Add("X-Request-Id", global::System.Guid.NewGuid().ToString());
				dictionary.Add("X-Platform", global::ReSekai.ReSekaiSourcePlatform.Name);
				try
				{
					string deviceModel = global::UnityEngine.SystemInfo.deviceModel;
					if (!string.IsNullOrEmpty(deviceModel))
					{
						dictionary.Add("X-DeviceModel", deviceModel);
					}
					string operatingSystem = global::UnityEngine.SystemInfo.operatingSystem;
					if (!string.IsNullOrEmpty(operatingSystem))
					{
						dictionary.Add("X-OperatingSystem", operatingSystem);
					}
					dictionary.Add("X-IF", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Idfa);
					dictionary.Add("X-KC", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.KeychainUdid);
					dictionary.Add("X-MA", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.MacAddr);
					{
						dictionary.Add("X-AI", string.Empty);
						dictionary.Add("X-GA", string.Empty);
					}
					string userExecuteLocationHeaderParam = this.GetUserExecuteLocationHeaderParam();
					if (!userExecuteLocationHeaderParam.IsNullOrEmpty())
					{
						dictionary.Add("X-User-Execute-Location", userExecuteLocationHeaderParam);
					}
					dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
				global::System.Collections.Generic.Dictionary<string, string> optionalRequestHeader = OptionalRequestHeader;
				if (optionalRequestHeader != null)
				{
					foreach (string key in optionalRequestHeader.Keys)
					{
						dictionary.Add(key, OptionalRequestHeader[key]);
					}
				}
				switch (base.method)
				{
				case Method.DELETE:
					http.Delete(api, null, dictionary);
					break;
				default:
				{
					byte[] plainBytes = new byte[0];
					A val = request;
					if (val != null)
					{
						plainBytes = global::CP.BinarySerializer.Serialize(val);
					}
					byte[] data = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.Crypt.Encrypt(plainBytes);
					http.SetUpRequest(api, base.method.ToString(), new global::UnityEngine.Networking.UploadHandlerRaw(data), dictionary);
					break;
				}
				case Method.GET:
					http.Get(api, dictionary);
					break;
				}
				if (global::UnityEngine.Application.internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
				{
					currentState = APIState.NotReachable;
					CallBackReponse(null);
					Completed();
					yield break;
				}
				http.SetCertificateHandler(certificateHandler);
				http.SendRequest();
			}
			catch (global::System.Exception exception2)
			{
				global::CP.LogUtility.LogException(exception2);
				currentState = APIState.SentFailed;
				clientErrorResponse = null;
				goto IL_2341;
			}
			currentState = APIState.WaitResponse;
			_ = global::UnityEngine.Time.realtimeSinceStartup;
			yield return parentObj.StartCoroutine(http.WaitForResponse());
			if (http.ResponseHeaders != null)
			{
				if (http.ResponseHeaders.ContainsKey("X-Session-Token"))
				{
					string text = http.ResponseHeaders["X-Session-Token"];
					if (!string.IsNullOrEmpty(text))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SessionToken = text;
					}
				}
				if (http.ResponseHeaders.ContainsKey("X-Login-Bonus-Status"))
				{
					string value = http.ResponseHeaders["X-Login-Bonus-Status"];
					if (!string.IsNullOrEmpty(value))
					{
						bool.TryParse(value, out var loginBonusStatus);
						UserDataManager.LoginBonusStatus = loginBonusStatus;
					}
				}
			}
			global::CP.UnityWebRequestClient unityWebRequestClient = http;
			global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
			global::CP.HttpResult.Status httpStatus = resultInfo.HttpStatus;
			APIState aPIState;
			APIState aPIState2;
			bool flag3;
			global::System.Exception exception4;
			ClientErrorResponse clientErrorResponse2;
			APIState aPIState3;
			int statusCode;
			bool flag;
			bool flag2;
			if ((uint)(httpStatus + -2) > 8u)
			{
				aPIState = APIState.UnknownFailed;
			}
			else
			{
				ClientErrorResponse clientErrorResponse3 = default;
				bool isUnarchiveFlg;
				switch (httpStatus + -2)
				{
				case global::CP.HttpResult.Status.Informational:
					break;
				case global::CP.HttpResult.Status.ClientError:
					aPIState = APIState.Timeout;
					goto IL_2059;
				case global::CP.HttpResult.Status.ServerError:
					aPIState = APIState.ConnectionFailed;
					goto IL_2059;
				case global::CP.HttpResult.Status.Timeout:
					aPIState = APIState.UnknownFailed;
					goto IL_2059;
				case global::CP.HttpResult.Status.ConnectionError:
					aPIState = APIState.UnknownFailed;
					goto IL_2059;
				case global::CP.HttpResult.Status.Exception:
					aPIState = APIState.Interrupted;
					goto IL_2059;
				case global::CP.HttpResult.Status.Redirection:
					try
					{
						if (resultInfo.StatusCode == 503)
						{
							clientErrorResponse3 = null;
							if (unityWebRequestClient.ResponseBytes == null)
							{
								clientErrorResponse = null;
								aPIState2 = APIState.ServerMaintenance;
							}
							else
							{
								global::CP.UnityWebRequestClient unityWebRequestClient2 = http;
								clientErrorResponse3 = null;
								clientErrorResponse3 = null;
								byte[] responseBytes = unityWebRequestClient2.ResponseBytes;
								clientErrorResponse3 = null;
								if (responseBytes.Length == 0)
								{
									clientErrorResponse = null;
									aPIState2 = APIState.ServerMaintenance;
								}
								else
								{
									global::CP.UnityWebRequestClient httpClient = http;
									clientErrorResponse3 = null;
									clientErrorResponse = (convertedErrorResponse = ConvertResponse<ClientErrorResponse>(httpClient));
									clientErrorResponse3 = clientErrorResponse;
									if (clientErrorResponse != null)
									{
										string errorCode = clientErrorResponse.ErrorCode;
										clientErrorResponse3 = clientErrorResponse;
										flag3 = errorCode == "under_module_maintenance";
										goto IL_14cf;
									}
									clientErrorResponse = null;
									aPIState2 = APIState.ServerMaintenance;
								}
							}
							currentState = aPIState2;
							goto IL_2303;
						}
						currentState = APIState.HttpServerError;
						clientErrorResponse3 = null;
						object[] array = new object[4];
						global::CP.UnityWebRequestClient unityWebRequestClient3 = http;
						clientErrorResponse3 = null;
						global::CP.HttpResult resultInfo2 = unityWebRequestClient3.ResultInfo;
						clientErrorResponse3 = null;
						int statusCode2 = resultInfo2.StatusCode;
						clientErrorResponse3 = null;
						object obj = statusCode2;
						clientErrorResponse3 = null;
						if (obj != null)
						{
							object obj2 = obj as object;
							clientErrorResponse3 = null;
							if (obj2 == null)
							{
								clientErrorResponse3 = null;
								global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
								clientErrorResponse3 = null;
								throw ex;
							}
						}
						clientErrorResponse3 = null;
						array[0] = obj;
						clientErrorResponse3 = null;
						Method method = base.method;
						clientErrorResponse3 = null;
						object obj3 = method;
						if (obj3 != null)
						{
							object obj4 = obj3 as object;
							clientErrorResponse3 = null;
							if (obj4 == null)
							{
								clientErrorResponse3 = null;
								global::System.ArrayTypeMismatchException ex2 = new global::System.ArrayTypeMismatchException();
								clientErrorResponse3 = null;
								throw ex2;
							}
						}
						clientErrorResponse3 = null;
						array[1] = obj3;
						clientErrorResponse3 = null;
						string text2 = api;
						if (text2 != null)
						{
							object obj5 = text2 as object;
							clientErrorResponse3 = null;
							if (obj5 == null)
							{
								clientErrorResponse3 = null;
								global::System.ArrayTypeMismatchException ex3 = new global::System.ArrayTypeMismatchException();
								clientErrorResponse3 = null;
								throw ex3;
							}
						}
						clientErrorResponse3 = null;
						array[2] = text2;
						clientErrorResponse3 = null;
						global::CP.UnityWebRequestClient unityWebRequestClient4 = http;
						clientErrorResponse3 = null;
						global::CP.HttpResult resultInfo3 = unityWebRequestClient4.ResultInfo;
						clientErrorResponse3 = null;
						object obj6 = resultInfo3.HttpStatus;
						clientErrorResponse3 = null;
						string text3 = ((global::System.Enum)obj6).ToString();
						if (text3 != null)
						{
							object obj7 = text3 as object;
							clientErrorResponse3 = null;
							if (obj7 == null)
							{
								clientErrorResponse3 = null;
								global::System.ArrayTypeMismatchException ex4 = new global::System.ArrayTypeMismatchException();
								clientErrorResponse3 = null;
								throw ex4;
							}
						}
						clientErrorResponse3 = null;
						array[3] = text3;
						clientErrorResponse3 = null;
						clientErrorResponse3 = null;
						global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.WebRequestError, "{0} {1} {2} ({3})", array);
						clientErrorResponse = null;
					}
					catch (global::System.Exception ex5)
					{
						exception4 = ex5;
						currentState = APIState.HttpServerError;
						clientErrorResponse2 = clientErrorResponse3;
						goto IL_1e69;
					}
					goto IL_2303;
				case global::CP.HttpResult.Status.Success:
					currentState = APIState.HttpClientError;
					if (resultInfo.StatusCode != 403)
					{
						clientErrorResponse2 = null;
					}
					else if (unityWebRequestClient.ResponseBytes == null)
					{
						clientErrorResponse2 = null;
					}
					else if (http.ResponseBytes.Length == 0)
					{
						clientErrorResponse2 = null;
					}
					else
					{
						global::CP.UnityWebRequestClient httpClient2 = http;
						try
						{
							clientErrorResponse2 = ConvertResponse<ClientErrorResponse>(httpClient2);
						}
						catch (global::System.Exception)
						{
							global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.WebRequestError, "Cookie Error.");
							aPIState3 = APIState.CookieError;
							goto IL_2020;
						}
					}
					try
					{
						global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.WebRequestError, "[Response]{0} {1} {2} ({3})", http.ResultInfo.StatusCode, base.method, api, http.ResultInfo.HttpStatus.ToString());
						if (http.ResponseBytes == null)
						{
							clientErrorResponse = clientErrorResponse2;
						}
						else if (http.ResponseBytes.Length == 0)
						{
							clientErrorResponse = clientErrorResponse2;
						}
						else
						{
							clientErrorResponse = (convertedErrorResponse = ConvertResponse<ClientErrorResponse>(http));
							clientErrorResponse2 = clientErrorResponse;
						}
						if (clientErrorResponse == null)
						{
							clientErrorResponse = null;
						}
						else
						{
							global::CP.UnityWebRequestClient unityWebRequestClient5 = http;
							clientErrorResponse2 = clientErrorResponse;
							global::CP.HttpResult resultInfo4 = unityWebRequestClient5.ResultInfo;
							clientErrorResponse2 = clientErrorResponse;
							statusCode = resultInfo4.StatusCode;
							if ((uint)(statusCode + -400) > 9u)
							{
								goto IL_1e99;
							}
							switch (statusCode + -400)
							{
							case 1:
							case 2:
							case 4:
							case 5:
							case 7:
							case 8:
								break;
							case 6:
								aPIState2 = APIState.UpdateRuleAgreementRequired;
								currentState = aPIState2;
								goto IL_2303;
							case 9:
							{
								string errorCode4 = clientErrorResponse.ErrorCode;
								clientErrorResponse2 = clientErrorResponse;
								if (errorCode4 == "out_of_period_2022_april_fool")
								{
									aPIState2 = APIState.OutOfPeriodAprilFool2022;
									currentState = aPIState2;
									goto IL_2303;
								}
								clientErrorResponse2 = clientErrorResponse;
								flag = errorCode4 == "user_block_count_limit";
								goto IL_1e36;
							}
							case 3:
							{
								string errorCode3 = clientErrorResponse.ErrorCode;
								clientErrorResponse2 = clientErrorResponse;
								if (errorCode3 == "cs_ban")
								{
									aPIState2 = APIState.CSBan;
								}
								else
								{
									clientErrorResponse2 = clientErrorResponse;
									if (errorCode3 == "login_ban")
									{
										aPIState2 = APIState.LoginBan;
									}
									else
									{
										clientErrorResponse2 = clientErrorResponse;
										if (!(errorCode3 == "cs_inspecting"))
										{
											clientErrorResponse2 = clientErrorResponse;
											if (errorCode3 == "session_error")
											{
												currentState = APIState.InvalidToken;
												clientErrorResponse2 = clientErrorResponse;
												UserAccountManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance;
												clientErrorResponse2 = clientErrorResponse;
												clientErrorResponse2 = clientErrorResponse;
												if (instance.IsLogin)
												{
													clientErrorResponse2 = clientErrorResponse;
													APIManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
													clientErrorResponse2 = clientErrorResponse;
													instance2.SessionToken = string.Empty;
													clientErrorResponse2 = clientErrorResponse;
												}
											}
											break;
										}
										aPIState2 = APIState.CSInspecting;
									}
								}
								currentState = aPIState2;
								goto IL_2303;
							}
							default:
							{
								string errorCode2 = clientErrorResponse.ErrorCode;
								clientErrorResponse2 = clientErrorResponse;
								flag2 = errorCode2 == "cheat";
								goto IL_1e78;
							}
							}
						}
					}
					catch (global::System.Exception ex7)
					{
						exception4 = ex7;
						goto IL_1e69;
					}
					goto IL_2303;
				default:
					if (resultInfo.StatusCode != 200)
					{
						aPIState = APIState.HttpServerError;
						goto IL_2059;
					}
					currentState = APIState.Reveived;
					isUnarchiveFlg = isUnarchive;
					try
					{
						response = ConvertResponse<B>(unityWebRequestClient, isUnarchiveFlg);
						aPIState2 = APIState.Complete;
						clientErrorResponse = null;
					}
					catch (global::System.Exception exception3)
					{
						global::CP.LogUtility.LogErrorNoPrefix($"{api}");
						global::CP.LogUtility.LogException(exception3);
						aPIState3 = APIState.ResponseDeserializeFailed;
						goto IL_2020;
					}
					currentState = aPIState2;
					goto IL_2303;
				}
				aPIState = APIState.UnknownFailed;
			}
			goto IL_2059;
			IL_2303:
			this.OnAPIPrepareReponse?.Invoke(this);
			goto IL_2341;
			IL_2059:
			currentState = aPIState;
			global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.WebRequestError, "{0} {1} {2} ({3})", http.ResultInfo.StatusCode, base.method, api, http.ResultInfo.HttpStatus.ToString());
			clientErrorResponse = null;
			goto IL_2303;
			IL_1e36:
			if (flag)
			{
				aPIState2 = APIState.UserBlockCountLimit;
				currentState = aPIState2;
				goto IL_2303;
			}
			goto IL_2303;
			IL_1e99:
			if (statusCode == 426)
			{
				currentState = APIState.UpdateDataRequired;
				currentAppState = AppState.UpdateDataVersion;
			}
			goto IL_2303;
			IL_1e78:
			if (flag2)
			{
				aPIState2 = APIState.Cheat;
				currentState = aPIState2;
				goto IL_2303;
			}
			goto IL_2303;
			IL_2020:
			currentState = aPIState3;
			clientErrorResponse2 = null;
			clientErrorResponse = clientErrorResponse2;
			goto IL_2303;
			IL_2341:
			CallBackReponse(clientErrorResponse);
			Completed();
			yield break;
			IL_14cf:
			aPIState2 = ((!flag3) ? APIState.ServerMaintenance : APIState.ModuleMaintenance);
			currentState = aPIState2;
			goto IL_2303;
			IL_1e69:
			global::CP.LogUtility.LogException(exception4);
			clientErrorResponse = clientErrorResponse2;
			goto IL_2303;
		}

		private string GetUserExecuteLocationHeaderParam()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.ExistsInstance)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Mysekai)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Core)
					{
						return string.Empty;
					}
					if ((uint)(global::Sekai.Core.EntryPoint.PlayMode + -5) > 1u)
					{
						return string.Empty;
					}
					return UserExecuteLocation.virtual_live.ToString();
				}
				return UserExecuteLocation.mysekai.ToString();
			}
			return string.Empty;
		}

		public global::System.Collections.IEnumerator SendStubRequest(global::UnityEngine.MonoBehaviour parentObj)
		{
			try
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Content-Type", "application/json");
				dictionary.Add("Accept", "application/json");
				http.Get(api, dictionary);
				http.SendRequest();
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError($"Exception raised! [Source]{ex.Source} [Message]{ex.Message}");
				currentState = APIState.SentFailed;
				goto IL_055d;
			}
			global::CP.UnityWebRequestClient unityWebRequestClient = http;
			currentState = APIState.WaitResponse;
			yield return parentObj.StartCoroutine(unityWebRequestClient.WaitForResponse());
			global::CP.UnityWebRequestClient unityWebRequestClient2 = http;
			global::CP.HttpResult.Status httpStatus = unityWebRequestClient2.ResultInfo.HttpStatus;
			APIState aPIState;
			if ((uint)(httpStatus + -2) > 8u)
			{
				aPIState = APIState.UnknownFailed;
			}
			else
			{
				switch (httpStatus + -2)
				{
				case global::CP.HttpResult.Status.Informational:
					aPIState = APIState.UnknownFailed;
					break;
				case global::CP.HttpResult.Status.Success:
					aPIState = APIState.HttpClientError;
					break;
				case global::CP.HttpResult.Status.Redirection:
					aPIState = APIState.HttpServerError;
					break;
				case global::CP.HttpResult.Status.ClientError:
					aPIState = APIState.Timeout;
					break;
				case global::CP.HttpResult.Status.ServerError:
					aPIState = APIState.ConnectionFailed;
					break;
				case global::CP.HttpResult.Status.Timeout:
					aPIState = APIState.UnknownFailed;
					break;
				case global::CP.HttpResult.Status.ConnectionError:
					aPIState = APIState.UnknownFailed;
					break;
				case global::CP.HttpResult.Status.Exception:
					aPIState = APIState.Interrupted;
					break;
				default:
					currentState = APIState.Reveived;
					try
					{
						response = global::CP.JsonSerializer.FromJson<B>(unityWebRequestClient2.ResponseText);
						aPIState = APIState.Complete;
					}
					catch (global::System.Exception ex2)
					{
						global::CP.LogUtility.LogError($"{api}");
						global::CP.LogUtility.LogError($"Exception raised! \n[Source]{ex2.Source} \n[Message]{ex2.Message}\n [StackTrace]{ex2.StackTrace}");
						aPIState = APIState.ResponseDeserializeFailed;
					}
					break;
				}
			}
			currentState = aPIState;
			this.OnAPIPrepareReponse?.Invoke(this);
			IL_055d:
			CallBackReponse(null);
			Completed();
		}

		public T ConvertResponse<T>(global::CP.UnityWebRequestClient httpClient, bool isUnarchiveFlg = true)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			T val;
			if (typeof(T) == typeof(EmptyResponse))
			{
				val = default;
			}
			else
			{
				byte[] responseBytes = httpClient.ResponseBytes;
				if (responseBytes != null)
				{
					if (responseBytes.Length == 0)
					{
						val = default;
					}
					else
					{
						if (isUnarchiveFlg)
						{
							val = global::CP.BinarySerializer.Deserialize<T>(global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.Crypt.DecryptBytes(responseBytes));
						}
						else
						{
							val = (T)(object)((responseBytes is T) ? responseBytes : null);
							if (val == null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
					}
				}
				else
				{
					val = default;
				}
			}
			return val;
		}

		protected void Completed()
		{
			requestCoroutineID = null;
			this.OnAPICompleted?.Invoke(this);
		}

		protected void CallBackReponse(ClientErrorResponse errorResponse)
		{
			APIState aPIState = (ErrorCause = currentState);
			if (aPIState == APIState.Complete)
			{
				currentState = APIState.SuccessComplete;
				result = new APIResult(APIState.SuccessComplete, errorResponse);
			}
			else
			{
				result = new APIResult(aPIState, errorResponse);
				currentState = APIState.FailedComplete;
			}
			this.OnAPICallBackReponse?.Invoke(this);
		}

		protected void PrepareReponse()
		{
			this.OnAPIPrepareReponse?.Invoke(this);
		}
	}
}
