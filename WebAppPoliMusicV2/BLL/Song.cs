using System;
using System.Data;

namespace WebAppPoliMusicV2.BLL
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
            return new DAL.Song(strConnectionString).Read();
        }

        public DataTable Search(string songName)
        {
            if (songName == null || songName.Trim() == string.Empty)
            {
                return Read();
            }
            return new DAL.Song(strConnectionString).SearchByName(songName.Trim());
        }

        public int AddPlay(int idSong)
        {
            if (idSong <= 0)
            {
                return 0;
            }
            return new DAL.Song(strConnectionString).AddPlay(idSong);
        }
    }
}
