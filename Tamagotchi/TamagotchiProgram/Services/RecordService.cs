using Tamagotchi.TamagotchiProgram.Utils;

namespace Tamagotchi.TamagotchiProgram.Services
{
    public class RecordService
    {
        private readonly string _folder = "Saves";
        private readonly string _path;

        public RecordService()
        {
            if (!Directory.Exists(_folder))
                Directory.CreateDirectory(_folder);

            _path = Path.Combine(_folder, "best_record.txt");

            if (!File.Exists(_path))
                File.WriteAllText(_path, "0");
        }

        public int LoadRecord()
        {
            try
            {
                string txt = File.ReadAllText(_path);
                return int.TryParse(txt, out int sec) ? sec : 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to load best record", ex);
                throw new RecordServiceException("Error reading best_record.txt", ex);
            }
        }

        public void SaveRecord(int seconds)
        {
            try
            {
                File.WriteAllText(_path, seconds.ToString());
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to save best record", ex);
                throw new RecordServiceException("Error writing best_record.txt", ex);
            }
        }
    }
}