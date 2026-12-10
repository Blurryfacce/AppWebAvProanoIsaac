namespace WebAppPoliMusicV4.Models
{
    public class SongModel
    {
        //La definición de esta clase es la misma que se colocó en la WebAPI (WebApiPoliMusicRestXMLV4)
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
