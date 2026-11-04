<%@ Page Title="Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="SongContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pm-hero { background: linear-gradient(120deg, #1f1c2c 0%, #3a1c71 55%, #d76d77 100%); color: #fff; border-radius: 16px; padding: 28px 32px; margin: 24px 0; display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:16px; }
        .pm-hero h1 { font-size: 30px; font-weight: 700; margin: 0; }
        .pm-hero p { margin: 6px 0 0; opacity: .85; }
        .pm-user { display:flex; align-items:center; gap:12px; background: rgba(255,255,255,.12); padding: 8px 16px 8px 8px; border-radius: 40px; }
        .pm-user img { width: 44px; height: 44px; border-radius: 50%; object-fit: cover; border: 2px solid #fff; }
        .pm-user small { display:block; opacity:.8; font-size:12px; }
        .pm-toolbar { display:flex; gap:10px; align-items:center; flex-wrap:wrap; margin-bottom: 16px; }
        .pm-toolbar .form-control { max-width: 420px; }
        .pm-count { margin-left:auto; color:#6c757d; font-size: 14px; }
        .pm-grid { width:100%; border-collapse: separate; border-spacing: 0 8px; }
        .pm-grid th { color:#6c757d; font-size: 12px; text-transform: uppercase; letter-spacing: 1px; padding: 6px 14px; border: 0; }
        .pm-grid td { background:#fff; padding: 12px 14px; vertical-align: middle; border-top: 1px solid #eee; border-bottom: 1px solid #eee; }
        .pm-grid td:first-child { border-left: 1px solid #eee; border-radius: 12px 0 0 12px; }
        .pm-grid td:last-child { border-right: 1px solid #eee; border-radius: 0 12px 12px 0; }
        .pm-grid tr.playing td { background: #f3ecff; border-color: #c9b3ff; }
        .pm-num { color:#adb5bd; width: 48px; font-weight: 600; }
        .pm-song { font-weight: 600; color:#212529; }
        .pm-album { color:#6c757d; font-size: 14px; }
        .pm-plays { text-align:center; }
        .pm-plays span { display:inline-block; min-width: 38px; padding: 2px 10px; border-radius: 20px; background:#efe7ff; color:#5a2ea6; font-weight:700; }
        .pm-grid audio { width: 270px; height: 36px; }
        .pm-empty { padding: 24px; color:#6c757d; text-align:center; }
    </style>

    <div class="pm-hero">
        <div>
            <h1>&#127925; Canciones</h1>
            <p>Escucha las canciones registradas en BDD_PoliMusic &mdash; arquitectura N-Tier (.NET Framework 4.8)</p>
        </div>
        <div class="pm-user">
            <asp:Image ID="imgUser" runat="server" AlternateText="Usuario" />
            <div>
                <small>Sesión iniciada como</small>
                <asp:Label ID="lblUserName" runat="server" Font-Bold="true"></asp:Label>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlSearch" runat="server" CssClass="pm-toolbar" DefaultButton="btnSearch">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Buscar canción por nombre..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Buscar" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
        <asp:LinkButton ID="lnkShowAll" runat="server" CssClass="btn btn-outline-secondary" OnClick="lnkShowAll_Click">Ver todas</asp:LinkButton>
        <asp:Label ID="lblCount" runat="server" CssClass="pm-count"></asp:Label>
    </asp:Panel>

    <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" CssClass="pm-grid" GridLines="None"
        DataKeyNames="ID_SONG" OnRowDataBound="gvSongs_RowDataBound">
        <Columns>
            <asp:BoundField HeaderText="#" ItemStyle-CssClass="pm-num" />
            <asp:BoundField DataField="SONG_NAME" HeaderText="Canción" ItemStyle-CssClass="pm-song" />
            <asp:BoundField DataField="ALBUMS" HeaderText="Álbum(es)" ItemStyle-CssClass="pm-album" />
            <asp:TemplateField HeaderText="Reproducciones" ItemStyle-CssClass="pm-plays" HeaderStyle-CssClass="text-center">
                <ItemTemplate><span class="plays"><%# Eval("PLAYS") %></span></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Reproducir">
                <ItemTemplate>
                    <audio controls="controls" preload="none" data-id='<%# Eval("ID_SONG") %>' src='<%# GetSongUrl(Eval("SONG_PATH")) %>'>
                        Tu navegador no soporta audio HTML5.
                    </audio>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="pm-empty">No se encontraron canciones.</div>
        </EmptyDataTemplate>
    </asp:GridView>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block mt-2"></asp:Label>

    <script type="text/javascript">
        // Una canción a la vez, resalta la fila activa y registra la reproducción en la BDD
        (function () {
            var players = document.querySelectorAll('audio[data-id]');
            var counted = {};
            players.forEach(function (player) {
                player.addEventListener('play', function () {
                    players.forEach(function (other) {
                        if (other !== player) { other.pause(); }
                        other.closest('tr').classList.remove('playing');
                    });
                    var row = player.closest('tr');
                    row.classList.add('playing');
                    var id = player.getAttribute('data-id');
                    if (!counted[id]) {
                        counted[id] = true;
                        fetch('<%= ResolveUrl("~/Song") %>?play=' + encodeURIComponent(id), { credentials: 'same-origin' })
                            .then(function (r) {
                                if (r.ok) {
                                    var badge = row.querySelector('.plays');
                                    badge.textContent = (parseInt(badge.textContent, 10) || 0) + 1;
                                }
                            });
                    }
                });
                player.addEventListener('error', function () {
                    player.closest('tr').querySelector('.pm-album').textContent += ' (archivo no disponible)';
                }, true);
            });
        })();
    </script>
</asp:Content>
