using GymMangmentSystem01.Services.Interfaces;

namespace GymMangmentSystem01.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly string[ ] AllowedExtensions =[".jpg", ".jpeg", ".png"];
        private readonly IWebHostEnvironment _env;
        private readonly ILogger _logger;

        public AttachmentService ( IWebHostEnvironment env , ILogger logger )
        {
            _env = env;
            _logger = logger;
        }

        public async Task<string?> UploadAsync ( Stream fileStream , string fileName , string folderName , CancellationToken ct = default )
        {
            if ( fileStream is null || !fileStream.CanRead )
                return null;
            if ( fileStream.Length > MaxFileSize )
            {
                _logger.LogWarning ( "Rejected Upload: File size exceeds the limit." );
                return null;
            }
            var extension = Path.GetExtension ( fileName ).ToLowerInvariant ( );
            if ( extension is null || !AllowedExtensions.Contains ( extension ) )
            {
                _logger.LogWarning ( "Rejected Upload: File extension is not allowed." );
                return null;
            }
            var UploadFolderPath = GetFolderPath ( folderName );
            Directory.CreateDirectory ( UploadFolderPath );
            var StoredFileName = $"{Guid.NewGuid ( )}{extension}";
            var filePath = Path.Combine ( UploadFolderPath , StoredFileName );

            try
            {
                await using  var fs = new FileStream ( filePath , FileMode.Create ,FileAccess.Write,FileShare.None);

                await fileStream.CopyToAsync ( fs , ct );

                return StoredFileName;

            }
            catch ( Exception ex )
            {
                _logger.LogError ( ex , "Error occurred while uploading the file." );
                return null;
            }
        }
        public bool Delete ( string fileName , string folderName )
        {
            if ( string.IsNullOrEmpty ( fileName ) || string.IsNullOrEmpty ( folderName ) )
                return false;
            try
            {
                var fullPath = Path.Combine ( GetFolderPath ( folderName ) , fileName );
                if ( File.Exists ( fullPath ) ) return false;
                File.Delete ( fullPath );
                return true;
            }
            catch
            {
                _logger.LogError ( "Error occurred while deleting the file." );
                return false;
            }
        }

        public (Stream stream , string contentType)? GetFile ( string fileName , string folderName )
        {
            if ( string.IsNullOrEmpty ( fileName ) || string.IsNullOrEmpty ( folderName ) )
                return null;
            var fullPath = Path.Combine ( GetFolderPath ( folderName ) , fileName );
            if ( !File.Exists ( fullPath ) )
                return null;

            var contentType = Path.GetExtension ( fullPath ).ToLowerInvariant ( )switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream ( fullPath , FileMode.Open , FileAccess.Read , FileShare.Read );
            return (stream , contentType);

        }

        private string GetFolderPath ( string folderName ) => Path.Combine ( _env.WebRootPath , folderName );



    }
}
