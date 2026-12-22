using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    public class LoggingTestScript : MonoBehaviour
    {
        public void GlobalUnityLogger(LogType logType, string message)
        {
            
        }
        
        public void LoggerScript(LogType logType, string message, bool withSettings)
        {
            
        }
        
        public void UnityLoggerInstance(LogType logType, string message)
        {
            
        }
        
        public void DebugLog(LogType logType, string message, bool withContext)
        {
            
        }
        
        public void ThrowUnhandledException(string message)
        {
            throw new Exception(message);
        }
    }
}
