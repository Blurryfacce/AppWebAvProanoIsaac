using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV3
{
    public partial class Song : System.Web.UI.Page
    {
        string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Llamada asíncrona desde el reproductor (JS) para sumar una reproducción
            if (Request.QueryString["play"] != null)
            {
                RegisterPlay(Request.QueryString["play"]);
                return;
            }

            EntityLayer.PoliMusicV3.User user = Session[EntityLayer.PoliMusicV3.Util.Constants.USER] as EntityLayer.PoliMusicV3.User;
            if (user == null)
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/Login", true);
                return;
            }

            if (!Page.IsPostBack)
            {
                lblUserName.Text = Server.HtmlEncode(user.UserName);
                imgUser.ImageUrl = string.IsNullOrEmpty(user.Photo) ? "~/userImages/default.jpg" : user.Photo;
                LoadSongs(string.Empty);
            }
        }

        private void LoadSongs(string filter)
        {
            try
            {
                DataTable dtSongs = new BLL.PoliMusicV3.Song(strConnString).Search(filter);
                gvSongs.DataSource = dtSongs;
                gvSongs.DataBind();
                lblCount.Text = dtSongs.Rows.Count + (dtSongs.Rows.Count == 1 ? " canción" : " canciones");
                lblMessage.Text = string.Empty;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "No se pudo cargar el listado de canciones: " + ex.Message;
            }
        }

        private void RegisterPlay(string strIdSong)
        {
            int idSong;
            Response.Clear();
            Response.ContentType = "text/plain";
            if (int.TryParse(strIdSong, out idSong) && Session[EntityLayer.PoliMusicV3.Util.Constants.USER] != null)
            {
                new BLL.PoliMusicV3.Song(strConnString).AddPlay(idSong);
                Response.Write("ok");
            }
            else
            {
                Response.StatusCode = 400;
            }
            Response.End();
        }

        protected string GetSongUrl(object songPath)
        {
            string path = Convert.ToString(songPath);
            return path == string.Empty ? string.Empty : ResolveUrl(path);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSongs(txtSearch.Text);
        }

        protected void lnkShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadSongs(string.Empty);
        }

        protected void gvSongs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString("00");
            }
        }
    }
}
