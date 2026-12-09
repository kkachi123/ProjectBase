namespace ProjectRE
{
    using System;
    using System.IO;
    using UnityEngine;

    /// <summary>JSON 파일 1개에 월드 상태 데이터를 읽고 쓴다.</summary>
    public class JsonFileSaveStorage : ISaveStorage
    {
        private readonly string _path;

        public JsonFileSaveStorage(string path)
        {
            _path = path;
        }

        public bool Exists => File.Exists(_path);

        public bool TryRead(out WorldStateData data)
        {
            data = null;
            if (!Exists)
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

        public void Write(WorldStateData data) => File.WriteAllText(_path, JsonUtility.ToJson(data, true));

        public void Delete() => File.Delete(_path);
    }
}
