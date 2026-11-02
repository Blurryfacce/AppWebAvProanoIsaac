<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV2.Song" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>PoliMusic - Canciones</title>
    <style>
        :root { --bg:#10131a; --panel:#181d27; --line:#262d3b; --text:#e8ebf2; --muted:#8b93a7; --accent:#2ec4b6; --accent2:#ff9f1c; }
        * { box-sizing: border-box; }
        body { margin:0; font-family: "Segoe UI", Arial, sans-serif; background: var(--bg); color: var(--text); }
        .topbar { display:flex; align-items:center; justify-content:space-between; padding:14px 28px; background:var(--panel); border-bottom:1px solid var(--line); }
        .brand { font-size:22px; font-weight:700; letter-spacing:.5px; }
        .brand span { color: var(--accent); }
        .user { display:flex; align-items:center; gap:12px; font-size:14px; }
        .user img { width:38px; height:38px; border-radius:50%; object-fit:cover; border:2px solid var(--accent); }
        .user a { color: var(--accent2); text-decoration:none; font-weight:600; }
        .user a:hover { text-decoration:underline; }
        .wrap { max-width: 1100px; margin: 0 auto; padding: 28px; }
        h1 { margin: 0 0 4px; font-size: 28px; }
        .subtitle { color: var(--muted); margin: 0 0 22px; }
        .toolbar { display:flex; flex-wrap:wrap; gap:10px; align-items:center; margin-bottom:18px; }
        .toolbar input[type=text] { flex:1; min-width:220px; padding:10px 14px; border-radius:8px; border:1px solid var(--line); background:#0c0f15; color:var(--text); font-size:14px; }
        .btn { padding:10px 18px; border:0; border-radius:8px; background:var(--accent); color:#06231f; font-weight:700; cursor:pointer; }
        .btn:hover { filter:brightness(1.1); }
        .link { color: var(--muted); font-size:14px; }
        .count { margin-left:auto; color:var(--muted); font-size:13px; }
        .grid { width:100%; border-collapse:collapse; background:var(--panel); border-radius:12px; overflow:hidden; }
        .grid th { text-align:left; font-size:12px; text-transform:uppercase; letter-spacing:1px; color:var(--muted); padding:12px 16px; border-bottom:1px solid var(--line); background:#141924; }
        .grid td { padding:12px 16px; border-bottom:1px solid var(--line); vertical-align:middle; font-size:14px; }
        .grid tr:last-child td { border-bottom:0; }
        .grid tr.playing td { background: rgba(46,196,182,.10); }
        .grid tr:hover td { background: rgba(255,255,255,.03); }
        .num { color:var(--muted); width:50px; }
        .song { font-weight:600; }
        .album { color:var(--muted); }
        .plays { color: var(--accent2); font-weight:600; text-align:center; }
        audio { width: 260px; height: 34px; }
        .msg { display:block; margin-top:14px; color:#ff6b6b; }
        .empty { padding:24px; color:var(--muted); }
        footer { text-align:center; color:var(--muted); font-size:12px; padding:24px; }
    </style>
</head>
<body>
    <form id="formSong" runat="server">
        <div class="topbar">
            <div class="brand">Poli<span>Music</span></div>
            <div class="user">
                <asp:Image ID="imgUser" runat="server" AlternateText="Foto de usuario" />
                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                <asp:HyperLink ID="lnkLogout" runat="server" NavigateUrl="~/Logout.aspx">Cerrar sesión</asp:HyperLink>
            </div>
        </div>

        <div class="wrap">
            <h1>Canciones</h1>
            <p class="subtitle">Escucha las canciones registradas en BDD_PoliMusic directamente desde la tabla.</p>

            <div class="toolbar">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Buscar canción por nombre..."></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Buscar" CssClass="btn" OnClick="btnSearch_Click" />
                <asp:LinkButton ID="lnkShowAll" runat="server" CssClass="link" OnClick="lnkShowAll_Click">Ver todas</asp:LinkButton>
                <asp:Label ID="lblCount" runat="server" CssClass="count"></asp:Label>
            </div>

            <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" CssClass="grid" GridLines="None"
                DataKeyNames="ID_SONG" OnRowDataBound="gvSongs_RowDataBound">
                <Columns>
                    <asp:BoundField HeaderText="#" ItemStyle-CssClass="num" />
                    <asp:BoundField DataField="SONG_NAME" HeaderText="Canción" ItemStyle-CssClass="song" />
                    <asp:BoundField DataField="ALBUMS" HeaderText="Álbum(es)" ItemStyle-CssClass="album" />
                    <asp:BoundField DataField="PLAYS" HeaderText="Reproducciones" ItemStyle-CssClass="plays" HeaderStyle-HorizontalAlign="Center" />
                    <asp:TemplateField HeaderText="Reproducir">
                        <ItemTemplate>
                            <audio controls="controls" preload="none" data-id='<%# Eval("ID_SONG") %>' src='<%# GetSongUrl(Eval("SONG_PATH")) %>'>
                                Tu navegador no soporta audio HTML5.
                            </audio>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="empty">No se encontraron canciones.</div>
                </EmptyDataTemplate>
            </asp:GridView>

            <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
        </div>
        <footer>PoliMusic &middot; Aplicaciones Web Avanzadas &middot; WebApp monolítica .NET Framework 2.0</footer>
    </form>

    <script type="text/javascript">
        // Solo una canción a la vez, resalta la fila activa y registra la reproducción en la BDD
        (function () {
            var players = document.querySelectorAll('audio[data-id]');
            var counted = {};
            for (var i = 0; i < players.length; i++) {
                players[i].addEventListener('play', function () {
                    for (var j = 0; j < players.length; j++) {
                        if (players[j] !== this) { players[j].pause(); }
                        players[j].closest('tr').className = '';
                    }
                    var row = this.closest('tr');
                    row.className = 'playing';
                    var id = this.getAttribute('data-id');
                    if (!counted[id]) {
                        counted[id] = true;
                        fetch('Song.aspx?play=' + encodeURIComponent(id), { credentials: 'same-origin' }).then(function (r) {
                            if (r.ok) {
                                var cell = row.querySelector('.plays');
                                if (cell) { cell.textContent = (parseInt(cell.textContent, 10) || 0) + 1; }
                            }
                        });
                    }
                });
                players[i].addEventListener('error', function () {
                    this.closest('tr').querySelector('.album').textContent += ' (archivo no disponible)';
                }, true);
            }
        })();
    </script>
</body>
</html>
