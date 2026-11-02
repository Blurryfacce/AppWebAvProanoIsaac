using System;
using System.Data;
using System.Data.SqlClient;

namespace WebAppPoliMusicV2.DAL
{
    public class Song
    {
        private string strConnectionString;

        // Consulta base: canciones con los álbumes a los que pertenecen (vía TBL_TRACKLIST)
        private const string SELECT_SONGS =
            "SELECT s.[ID_SONG], s.[SONG_NAME], s.[SONG_PATH], ISNULL(s.[PLAYS], 0) AS [PLAYS], " +
            "ISNULL(STUFF((SELECT DISTINCT ', ' + a.[TITLE_ALBUM] " +
            "              FROM [TBL_TRACKLIST] t INNER JOIN [TBL_ALBUM] a ON a.[ID_ALBUM] = t.[ID_ALBUM] " +
            "              WHERE t.[ID_SONG] = s.[ID_SONG] FOR XML PATH('')), 1, 2, ''), '-') AS [ALBUMS] " +
            "FROM [TBL_SONG] s ";

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            DataTable dtSong = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(SELECT_SONGS + "ORDER BY s.[SONG_NAME]", con))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtSong);
                        return dtSong;
                    }
                }
            }
        }

        public DataTable SearchByName(string songName)
        {
            DataTable dtSong = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(SELECT_SONGS + "WHERE s.[SONG_NAME] LIKE @SONG_NAME ORDER BY s.[SONG_NAME]", con))
                {
                    cmd.Parameters.AddWithValue("@SONG_NAME", "%" + songName + "%");
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtSong);
                        return dtSong;
                    }
                }
            }
        }

        public int AddPlay(int idSong)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "UPDATE [TBL_SONG] SET [PLAYS] = ISNULL([PLAYS], 0) + 1 WHERE [ID_SONG] = @ID_SONG";
                    cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                    cmd.Connection = con;
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
