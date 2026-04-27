namespace Cinema.Services
{
    public class ActorService
    {
        public string? SaveImg(IFormFile img)
        {
            if (img == null || img.Length == 0)
                return null;

            var fileName =
                DateTime.Now.ToString("dd-MM-yyyy") + "-" +
                Guid.NewGuid() +
                Path.GetExtension(img.FileName);

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");

            // تأكد إن الفولدر موجود
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fullPath = Path.Combine(folderPath, fileName);

            using (var stream = System.IO.File.Create(fullPath))
            {
                img.CopyTo(stream);
            }

            return fileName;
        }
    }
}