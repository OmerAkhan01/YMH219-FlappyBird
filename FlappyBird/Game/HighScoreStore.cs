using System;
using System.Collections.Generic;
using System.IO;

namespace FlappyBird.Game
{
    /// <summary>
    /// Her zorluk seviyesi için en yüksek skoru metin dosyasında saklar.
    /// Dosya biçimi her satırda "Seviye=Skor" şeklindedir.
    /// </summary>
    public class HighScoreStore
    {
        private readonly Dictionary<Difficulty, int> _scores = new Dictionary<Difficulty, int>();

        public string FilePath { get; private set; }

        /// <summary>Son kaydetme/yükleme hatası (yoksa null). Oyun hata yüzünden durmaz.</summary>
        public string LastError { get; private set; }

        public HighScoreStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Dosya yolu boş olamaz.", "filePath");
            FilePath = filePath;
        }

        public static string GetDefaultPath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "YMH219-FlappyBird", "highscore.txt");
        }

        public int Get(Difficulty difficulty)
        {
            int score;
            return _scores.TryGetValue(difficulty, out score) ? score : 0;
        }

        /// <summary>Skor rekor ise kaydeder ve true döner.</summary>
        public bool TrySetRecord(Difficulty difficulty, int score)
        {
            if (score <= Get(difficulty))
                return false;

            _scores[difficulty] = score;
            Save();
            return true;
        }

        public void Load()
        {
            _scores.Clear();
            LastError = null;

            if (!File.Exists(FilePath))
                return;

            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('=');
                        Difficulty difficulty;
                        int score;
                        // Bozuk satırlar sessizce atlanır.
                        if (parts.Length == 2 &&
                            Enum.TryParse(parts[0].Trim(), out difficulty) &&
                            int.TryParse(parts[1].Trim(), out score) && score >= 0)
                        {
                            _scores[difficulty] = score;
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                LastError = "Rekor dosyası okunamadı: " + ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                LastError = "Rekor dosyasına erişim izni yok: " + ex.Message;
            }
        }

        public void Save()
        {
            LastError = null;
            try
            {
                string dir = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                using (StreamWriter writer = new StreamWriter(FilePath, false))
                {
                    foreach (KeyValuePair<Difficulty, int> pair in _scores)
                        writer.WriteLine(pair.Key + "=" + pair.Value);
                }
            }
            catch (IOException ex)
            {
                LastError = "Rekor kaydedilemedi: " + ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                LastError = "Rekor kaydetme izni yok: " + ex.Message;
            }
        }
    }
}
