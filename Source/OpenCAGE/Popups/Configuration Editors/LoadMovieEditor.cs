using CATHODE;
using CATHODE.Animations;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Linq;
using System.Xml.XPath;
using WeifenLuo.WinFormsUI.Docking;

namespace OpenCAGE.ConfigEditors
{
    public partial class LoadMovieEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        private BML _gblItem;

        public LoadMovieEditor() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/configs/loadscreen-movies/");

            _gblItem = new BML(Singleton.PathToAI + @"\DATA\GBL_ITEM.BML");

            var playlists = _gblItem.Content["item_database"]["movie_playlists"];
            foreach (XmlElement playlist in playlists)
            {
                moviePlaylists.Items.Add(playlist.GetAttribute("playlist_name"));
            }
            EndDraft();
            if (moviePlaylists.Enabled)
                moviePlaylists.SelectedIndex = 0;

            CloseOnConfigReset();
        }

        private void moviePlaylists_SelectedIndexChanged(object sender, EventArgs e)
        {
            var playlists = _gblItem.Content["item_database"]["movie_playlists"];
            foreach (XmlElement playlist in playlists)
            {
                if (playlist.GetAttribute("playlist_name") != moviePlaylists.Text)
                    continue;

                endWhenLoaded.Checked = playlist.GetAttribute("terminate_on_load_completed").ToLower() == "true";
                allowSkip.Checked = playlist.GetAttribute("allow_player_to_skip").ToLower() == "true";
                shuffle.Checked = playlist.GetAttribute("shuffle_playlist").ToLower() == "true";
                loop.Checked = playlist.GetAttribute("loop_playlist").ToLower() == "true";

                movieList.BeginUpdate();
                movieList.Items.Clear();
                foreach (XmlElement clip in playlist)
                    movieList.Items.Add(clip.GetAttribute("clip_name"));
                movieList.EndUpdate();
            }
        }

        private int? _previousPlaylist;

        private string PlaylistProblem(string name, XmlDocument doc)
        {
            name = name.Trim();
            if (name.Length == 0) return "Enter a playlist name.";
            if (string.Equals(name, LevelLoadingMovies.PlaylistName, StringComparison.OrdinalIgnoreCase))
                return "This name is reserved for a level's own loading movies.";
            var settings = new LevelLaunchSettings { LoadingPlaylist = name };
            string problem = settings.Problems(Singleton.PathToAI).FirstOrDefault();
            if (problem != null) return "Choose another name. " + problem + ".";
            foreach (string group in new[] { "movie_playlists", "image_playlists" })
            {
                var lists = doc["item_database"][group];
                if (lists != null && lists.ChildNodes.OfType<XmlElement>().Any(x =>
                    string.Equals(x.GetAttribute("playlist_name"), name, StringComparison.OrdinalIgnoreCase)))
                    return "A playlist with this name already exists.";
            }
            return null;
        }

        private void newPlaylist_Click(object sender, EventArgs e)
        {
            if (_previousPlaylist.HasValue)
            {
                int previous = _previousPlaylist.Value;
                moviePlaylists.Items.RemoveAt(moviePlaylists.SelectedIndex);
                EndDraft();
                moviePlaylists.SelectedIndex = previous;
                return;
            }

            using (var prompt = new RenameGeneric("", new RenameGeneric.RenameGenericContent
                { Title = "New Playlist", Description = "Playlist name", ButtonText = "Create" }))
            {
                var doc = _gblItem.Content;
                prompt.Validate = name => PlaylistProblem(name, doc);
                prompt.OnRenamed += name => StartDraft(name.Trim());
                prompt.ShowDialog(this);
            }
        }

        private void StartDraft(string name)
        {
            _previousPlaylist = moviePlaylists.SelectedIndex;
            moviePlaylists.SelectedIndex = moviePlaylists.Items.Add(name);
            removePlaylist.Enabled = moviePlaylists.Enabled = false;
            newPlaylist.Text = "Cancel New";
            movieList.Items.Clear();
            endWhenLoaded.Checked = loop.Checked = true;
            allowSkip.Checked = shuffle.Checked = false;
            groupBox1.Enabled = groupBox3.Enabled = btnSave.Enabled = true;
        }

        private void EndDraft()
        {
            _previousPlaylist = null;
            newPlaylist.Text = "New Playlist...";
            removePlaylist.Enabled = moviePlaylists.Enabled = groupBox1.Enabled = groupBox3.Enabled = btnSave.Enabled = moviePlaylists.Items.Count > 0;
        }

        private static string RemovalPrompt(string name)
        {
            string root = Singleton.PathToAI;
            var levels = CathodeLib.Level.GetLevels(root).Where(level =>
            {
                var settings = LevelLaunchSettings.Of(root, level);
                if (settings.HasMovies) return false;
                string current = string.IsNullOrWhiteSpace(settings.LoadingPlaylist)
                    ? LevelLaunchSettings.GamePlaylist(level) : settings.LoadingPlaylist.Trim();
                return string.Equals(current, name, StringComparison.OrdinalIgnoreCase);
            }).ToList();

            string message = $"Remove '{name}' from GBL_ITEM.BML?\n\nMovie files and level settings will be kept.";
            if (LevelLaunchPatches.Table.Any(entry => string.Equals(entry.Playlist, name, StringComparison.OrdinalIgnoreCase)))
                message += "\nThis is a built-in loading playlist.";
            if (levels.Count > 0)
            {
                message += "\n\nThese levels will need a replacement playlist:\n" + string.Join("\n", levels.Take(8));
                if (levels.Count > 8) message += $"\n…and {levels.Count - 8} more.";
            }
            return message;
        }

        private void removePlaylist_Click(object sender, EventArgs e)
        {
            int index = moviePlaylists.SelectedIndex;
            if (_previousPlaylist.HasValue || index < 0) return;
            string name = moviePlaylists.Text;
            try
            {
                if (string.Equals(name, LevelLoadingMovies.PlaylistName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("This playlist is managed by level settings.");
                if (MessageBox.Show(this, RemovalPrompt(name), "Remove Playlist", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                if (Singleton.CurrentBackupState != Singleton.BackupState.NONE)
                    throw new InvalidOperationException(Singleton.BusyText + ". Try again once it finishes.");

                var latest = new BML(_gblItem.Filepath);
                var doc = latest.Content;
                var playlists = doc["item_database"]?["movie_playlists"];
                var target = playlists?.ChildNodes.OfType<XmlElement>().SingleOrDefault(x => x.GetAttribute("playlist_name") == name);
                if (target == null)
                    throw new InvalidOperationException("This playlist was removed. Reopen Loadscreen Movies to refresh the list.");
                playlists.RemoveChild(target);
                latest.Content = doc;
                if (!latest.Save())
                    throw new IOException(latest.LastSaveError?.Message ?? "Could not write GBL_ITEM.BML.");

                _gblItem = latest;
                movieList.Items.Clear();
                moviePlaylists.Items.RemoveAt(index);
                EndDraft();
                moviePlaylists.SelectedIndex = Math.Min(index, moviePlaylists.Items.Count - 1);
                if (!LevelLaunchSettings.Playlists(Singleton.PathToAI).Contains(name))
                    foreach (var editor in Application.OpenForms.OfType<LevelLaunchSettingsEditor>().ToList())
                        editor.PlaylistRemoved(name);
                Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
            }
            catch (Exception ex) { ConfigEditorUtils.NotifyAutoSave(false, ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Singleton.CurrentBackupState != Singleton.BackupState.NONE)
                    throw new InvalidOperationException(Singleton.BusyText + ". Try again once it finishes.");

                string name = moviePlaylists.Text;
                var latest = new BML(_gblItem.Filepath);
                var doc = latest.Content;
                var playlists = doc["item_database"]?["movie_playlists"] ??
                    throw new InvalidDataException("GBL_ITEM.BML has no movie_playlists section.");
                XmlElement playlist;
                if (_previousPlaylist.HasValue)
                {
                    if (movieList.Items.Count == 0)
                        throw new InvalidOperationException("Add at least one movie before saving the new playlist.");
                    string problem = PlaylistProblem(name, doc);
                    if (problem != null) throw new InvalidOperationException(problem);
                    playlist = doc.CreateElement("movie_playlist", playlists.NamespaceURI);
                    playlist.SetAttribute("playlist_name", name);
                    playlists.AppendChild(playlist);
                }
                else
                {
                    playlist = playlists.ChildNodes.OfType<XmlElement>().FirstOrDefault(x => x.GetAttribute("playlist_name") == name)
                        ?? throw new InvalidOperationException("This playlist was removed. Reopen Loadscreen Movies to refresh the list.");
                    foreach (var old in playlist.ChildNodes.OfType<XmlElement>().Where(x => x.Name == "clip").ToList())
                        playlist.RemoveChild(old);
                }

                playlist.SetAttribute("terminate_on_load_completed", endWhenLoaded.Checked.ToString().ToLowerInvariant());
                playlist.SetAttribute("allow_player_to_skip", allowSkip.Checked.ToString().ToLowerInvariant());
                playlist.SetAttribute("shuffle_playlist", shuffle.Checked.ToString().ToLowerInvariant());
                playlist.SetAttribute("loop_playlist", loop.Checked.ToString().ToLowerInvariant());
                for (int i = 0; i < movieList.Items.Count; i++)
                {
                    XmlElement clip = doc.CreateElement("clip", playlist.NamespaceURI);
                    clip.SetAttribute("clip_name", movieList.Items[i].Text);
                    clip.SetAttribute("clip_index", i.ToString());
                    playlist.AppendChild(clip);
                }

                latest.Content = doc;
                if (!latest.Save())
                    throw new IOException(latest.LastSaveError?.Message ?? "Could not write GBL_ITEM.BML.");
                _gblItem = latest;
                if (_previousPlaylist.HasValue)
                {
                    EndDraft();
                    foreach (var editor in Application.OpenForms.OfType<LevelLaunchSettingsEditor>().ToList())
                        editor.IncludePlaylist(name);
                }
                Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
            }
            catch (Exception ex) { ConfigEditorUtils.NotifyAutoSave(false, ex.Message); }
        }

        private void addMovie_Click(object sender, EventArgs e)
        {
            using (var popup = new MovieSelectorPopup())
            {
                popup.OnMovieSelected += OnMovieSelected;
                popup.ShowDialog(this);
            }
        }
        private void OnMovieSelected(string movie)
        {
            movieList.Items.Add("Movies/" + movie);
        }

        private void removeMovie_Click(object sender, EventArgs e)
        {
            if (movieList.SelectedItems.Count == 0)
                return;

            movieList.Items.Remove(movieList.SelectedItems[0]);
        }

        private void moveMovieDown_Click(object sender, EventArgs e)
        {
            if (movieList.SelectedItems.Count == 0)
                return;

            ListViewItem item = movieList.SelectedItems[0];
            if (item.Index == movieList.Items.Count - 1) return;
            int index = item.Index + 1;

            movieList.Items.Remove(item);
            movieList.Items.Insert(index, item);
        }

        private void moveMovieUp_Click(object sender, EventArgs e)
        {
            if (movieList.SelectedItems.Count == 0)
                return;

            ListViewItem item = movieList.SelectedItems[0];
            if (item.Index == 0) return;
            int index = item.Index - 1;

            movieList.Items.Remove(item);
            movieList.Items.Insert(index, item);
        }
    }
}
