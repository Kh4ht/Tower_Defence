using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SaveManager
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public const int CURRENT_SAVE_VERSION = 1; // bump when schema changes

    private static readonly string FILE_NAME = "save.json";
    private static readonly string TEMP_NAME = "save.json.tmp";
    private static readonly string BACKUP_NAME = "save.json.bak";

    public static SaveData saveData = new();

    // Toggle encryption:
    public static bool UseEncryption = true;
    // WARNING: For real security, don't hardcode keys in game builds.
    // Use platform secure storage, server-based keys, or device-specific keys.
    public static string EncryptionKey = "change_this_to_a_long_secure_key_32chars";

    private static string SavePath => Path.Combine(Application.persistentDataPath, FILE_NAME);
    private static string TempPath => Path.Combine(Application.persistentDataPath, TEMP_NAME);
    private static string BackupPath => Path.Combine(Application.persistentDataPath, BACKUP_NAME);

    #endregion
    #region PRIVATE STATIC METHODS ████████████████████████████████████████████████████████████████████████████████████

    private static void TryRecoverFromBackup()
    {
        try
        {
            if (File.Exists(BackupPath))
            {
                File.Copy(BackupPath, SavePath, true);
                Debug.Log("SaveManager: Recovered save from backup.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("SaveManager: Failed to recover from backup: " + ex);
        }
    }

    #region AES Encryption helpers (AES-256 CBC with PKCS7)
    private static string EncryptString(string plainText, string key)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;
        using (var aes = Aes.Create())
        {
            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            byte[] keyBytes = new byte[32];
            var rawKey = Encoding.UTF8.GetBytes(key);
            Array.Copy(rawKey, keyBytes, Math.Min(rawKey.Length, keyBytes.Length));
            aes.Key = keyBytes;

            aes.GenerateIV();
            using (var encryptor = aes.CreateEncryptor())
            {
                byte[] plain = Encoding.UTF8.GetBytes(plainText);
                byte[] cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);

                // Prepend IV
                byte[] combined = new byte[aes.IV.Length + cipher.Length];
                Array.Copy(aes.IV, 0, combined, 0, aes.IV.Length);
                Array.Copy(cipher, 0, combined, aes.IV.Length, cipher.Length);
                return Convert.ToBase64String(combined);
            }
        }
    }

    private static string DecryptString(string cipherText, string key)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;
        try
        {
            var combined = Convert.FromBase64String(cipherText);
            using (var aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                byte[] keyBytes = new byte[32];
                var rawKey = Encoding.UTF8.GetBytes(key);
                Array.Copy(rawKey, keyBytes, Math.Min(rawKey.Length, keyBytes.Length));
                aes.Key = keyBytes;

                byte[] iv = new byte[16];
                Array.Copy(combined, 0, iv, 0, iv.Length);
                aes.IV = iv;

                int cipherLen = combined.Length - iv.Length;
                byte[] cipher = new byte[cipherLen];
                Array.Copy(combined, iv.Length, cipher, 0, cipherLen);

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] plain = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
                    return Encoding.UTF8.GetString(plain);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("SaveManager: Decrypt failed: " + ex.Message);
            // If decryption failed, return original string to avoid data loss path
            return cipherText;
        }
    }
    #endregion

    #endregion
    #region PUBLIC STATIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    // Load on start
    public static void Load()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                saveData = new SaveData();
                Save(); // write initial file
                return;
            }

            string raw = File.ReadAllText(SavePath);
            string json = UseEncryption ? DecryptString(raw, EncryptionKey) : raw;

            SaveData loaded = JsonUtility.FromJson<SaveData>(json);

            if (loaded == null)
            {
                Debug.LogWarning("SaveManager: failed to parse save file - creating new save.");
                saveData = new SaveData();
                Save();

                return;
            }

            // Version handling
            if (loaded.version < CURRENT_SAVE_VERSION)
            {
                loaded = SaveMigration.Migrate(loaded, loaded.version, CURRENT_SAVE_VERSION);
                loaded.version = CURRENT_SAVE_VERSION;
            }

            saveData = loaded;
        }
        catch (Exception ex)
        {
            Debug.LogError($"SaveManager: Load failed: {ex.Message}\nCreating fresh save file.");
            // Attempt to recover from backup
            TryRecoverFromBackup();
            saveData = new SaveData();
            Save();
        }
    }

    public static void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            string outData = UseEncryption ? EncryptString(json, EncryptionKey) : json;

            // Atomic write: write to temp then replace
            File.WriteAllText(TempPath, outData);

            if (File.Exists(BackupPath))
                File.Delete(BackupPath);

            if (File.Exists(SavePath))
                File.Move(SavePath, BackupPath);

            File.Move(TempPath, SavePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"SaveManager: Save failed: {ex}");
        }
    }

    public static HeroData GetSelectedHeroData()
    {
        return DB.Db.GetHeroDataByIDFast(saveData.selectedHeroID);
    }

    #endregion    
}
