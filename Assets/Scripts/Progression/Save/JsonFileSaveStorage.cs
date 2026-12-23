namespace ProjectRE
{
    using System;
    using System.IO;
    using UnityEngine;

    /// <summary>
    /// JSON 파일 1개에 월드 상태 데이터를 읽고 쓴다.
    /// 임시 파일에 다 쓴 뒤 교체하므로 쓰는 도중 꺼져도 이전 저장이 남는다.
    /// </summary>
    public class JsonFileSaveStorage : ISaveStorage
    {
        private readonly string _path;
        private readonly string _tempPath;

        public JsonFileSaveStorage(string path)
        {
            _path = path;
            _tempPath = path + ".tmp";
        }

        public bool TryRead(out WorldStateData data)
        {
            data = null;
            if (!File.Exists(_path))
                return false;

            try
            {
                data = JsonUtility.FromJson<WorldStateData>(File.ReadAllText(_path));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                Debug.LogWarning($"[JsonFileSaveStorage] Failed to read '{_path}': {e.Message}");
                return false;
            }

            return data != null;
        }

        public bool TryWrite(WorldStateData data)
        {
            try
            {
                File.WriteAllText(_tempPath, JsonUtility.ToJson(data, true));

                if (File.Exists(_path))
                    File.Replace(_tempPath, _path, null);
                else
                    File.Move(_tempPath, _path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[JsonFileSaveStorage] Failed to write '{_path}': {e.Message}");
                return false;
            }

            return true;
        }
    }
}
