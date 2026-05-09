namespace SecureAuthApp.Models
{
    public class EncryptedText
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string OriginalLabel { get; set; } = string.Empty;   // label/title for the entry
        public string CipherText { get; set; } = string.Empty;      // AES-encrypted content
        public string EncryptionKey { get; set; } = string.Empty;   // base64 AES key
        public string IV { get; set; } = string.Empty;              // base64 AES IV
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
