using System;
using System.Data;

namespace BLL.PoliMusicV3
{
    public class Song
    {
        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Read();
        }

        public DataTable Search(string songName)
        {
            if (songName == null || songName.Trim() == string.Empty)
            {
                return Read();
            }
            return new DAL.PoliMusicV3.Song(strConnectionString).SearchByName(songName.Trim());
        }

        public int AddPlay(int idSong)
        {
            if (idSong <= 0)
            {
                return 0;
            }
            return new DAL.PoliMusicV3.Song(strConnectionString).AddPlay(idSong);
        }
    }
}
