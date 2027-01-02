namespace OpenCAGE.ConfigEditors
{
    partial class LoadMovieEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.movieListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.moviePlaylistsFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadMovieEditor));
            this.funcHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.inheritHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.movieList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.moveMovieDown = new OpenCAGE.Theming.OCButton();
            this.moveMovieUp = new OpenCAGE.Theming.OCButton();
            this.removeMovie = new OpenCAGE.Theming.OCButton();
            this.addMovie = new OpenCAGE.Theming.OCButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.endWhenLoaded = new OpenCAGE.Theming.OCCheckBox();
            this.loop = new OpenCAGE.Theming.OCCheckBox();
            this.allowSkip = new OpenCAGE.Theming.OCCheckBox();
            this.shuffle = new OpenCAGE.Theming.OCCheckBox();
            this.removePlaylist = new OpenCAGE.Theming.OCButton();
            this.btnSave = new OpenCAGE.Theming.OCButton();
            this.newPlaylist = new OpenCAGE.Theming.OCButton();
            this.moviePlaylists = new OpenCAGE.Theming.OCComboBox();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.movieListFrame.SuspendLayout();
            this.moviePlaylistsFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // funcHeader
            // 
            this.funcHeader.Text = "Entity";
            this.funcHeader.Width = 595;
            // 
            // inheritHeader
            // 
            this.inheritHeader.Text = "Delay";
            this.inheritHeader.Width = 48;            // 
            // groupBox3
            // 
            // movieListFrame
            this.movieListFrame.Name = "movieListFrame";
            this.movieListFrame.Location = new System.Drawing.Point(6, 19);
            this.movieListFrame.Size = new System.Drawing.Size(427, 173);
            this.movieListFrame.TabIndex = 348;
            this.movieListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.movieList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movieList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.movieListFrame.Controls.Add(this.movieList);
            this.groupBox3.Controls.Add(this.movieListFrame);
            this.groupBox3.Controls.Add(this.moveMovieDown);
            this.groupBox3.Controls.Add(this.moveMovieUp);
            this.groupBox3.Controls.Add(this.removeMovie);
            this.groupBox3.Controls.Add(this.addMovie);
            this.groupBox3.Location = new System.Drawing.Point(12, 149);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(439, 232);
            this.groupBox3.TabIndex = 347;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Movies In Playlist";
            // 
            // movieList
            // 
            this.movieList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.movieList.FullRowSelect = true;
            this.movieList.HideSelection = false;
            this.movieList.MultiSelect = false;
            this.movieList.Name = "movieList";
            this.movieList.UseCompatibleStateImageBehavior = false;
            this.movieList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Movie";
            this.columnHeader1.Width = 366;
            // 
            // moveMovieDown
            // 
            this.moveMovieDown.Location = new System.Drawing.Point(353, 197);
            this.moveMovieDown.Name = "moveMovieDown";
            this.moveMovieDown.Size = new System.Drawing.Size(80, 28);
            this.moveMovieDown.TabIndex = 351;
            this.moveMovieDown.Text = "Move Down";
            this.moveMovieDown.UseVisualStyleBackColor = true;
            this.moveMovieDown.Click += new System.EventHandler(this.moveMovieDown_Click);
            // 
            // moveMovieUp
            // 
            this.moveMovieUp.Location = new System.Drawing.Point(267, 197);
            this.moveMovieUp.Name = "moveMovieUp";
            this.moveMovieUp.Size = new System.Drawing.Size(80, 28);
            this.moveMovieUp.TabIndex = 350;
            this.moveMovieUp.Text = "Move Up";
            this.moveMovieUp.UseVisualStyleBackColor = true;
            this.moveMovieUp.Click += new System.EventHandler(this.moveMovieUp_Click);
            // 
            // removeMovie
            // 
            this.removeMovie.Location = new System.Drawing.Point(181, 197);
            this.removeMovie.Name = "removeMovie";
            this.removeMovie.Size = new System.Drawing.Size(80, 28);
            this.removeMovie.TabIndex = 349;
            this.removeMovie.Text = "Remove";
            this.removeMovie.UseVisualStyleBackColor = true;
            this.removeMovie.Click += new System.EventHandler(this.removeMovie_Click);
            // 
            // addMovie
            // 
            this.addMovie.Location = new System.Drawing.Point(6, 197);
            this.addMovie.Name = "addMovie";
            this.addMovie.Size = new System.Drawing.Size(121, 28);
            this.addMovie.TabIndex = 347;
            this.addMovie.Text = "Add New";
            this.addMovie.UseVisualStyleBackColor = true;
            this.addMovie.Click += new System.EventHandler(this.addMovie_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.endWhenLoaded);
            this.groupBox1.Controls.Add(this.loop);
            this.groupBox1.Controls.Add(this.allowSkip);
            this.groupBox1.Controls.Add(this.shuffle);
            this.groupBox1.Location = new System.Drawing.Point(12, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(439, 68);
            this.groupBox1.TabIndex = 330;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Playlist Settings";
            // 
            // endWhenLoaded
            // 
            this.endWhenLoaded.AutoSize = true;
            this.endWhenLoaded.Location = new System.Drawing.Point(95, 20);
            this.endWhenLoaded.Name = "endWhenLoaded";
            this.endWhenLoaded.Size = new System.Drawing.Size(195, 17);
            this.endWhenLoaded.TabIndex = 348;
            this.endWhenLoaded.Text = "End Playlist When Loading Finished";
            this.endWhenLoaded.UseVisualStyleBackColor = true;
            // 
            // loop
            // 
            this.loop.AutoSize = true;
            this.loop.Location = new System.Drawing.Point(95, 43);
            this.loop.Name = "loop";
            this.loop.Size = new System.Drawing.Size(50, 17);
            this.loop.TabIndex = 350;
            this.loop.Text = "Loop";
            this.loop.UseVisualStyleBackColor = true;
            // 
            // allowSkip
            // 
            this.allowSkip.AutoSize = true;
            this.allowSkip.Location = new System.Drawing.Point(10, 20);
            this.allowSkip.Name = "allowSkip";
            this.allowSkip.Size = new System.Drawing.Size(75, 17);
            this.allowSkip.TabIndex = 351;
            this.allowSkip.Text = "Allow Skip";
            this.allowSkip.UseVisualStyleBackColor = true;
            // 
            // shuffle
            // 
            this.shuffle.AutoSize = true;
            this.shuffle.Location = new System.Drawing.Point(10, 43);
            this.shuffle.Name = "shuffle";
            this.shuffle.Size = new System.Drawing.Size(59, 17);
            this.shuffle.TabIndex = 349;
            this.shuffle.Text = "Shuffle";
            this.shuffle.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(315, 387);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(136, 33);
            this.btnSave.TabIndex = 326;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // moviePlaylists
            // 
            this.moviePlaylists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.moviePlaylists.FormattingEnabled = true;
            this.moviePlaylists.Name = "moviePlaylists";
            this.moviePlaylists.SelectedIndexChanged += new System.EventHandler(this.moviePlaylists_SelectedIndexChanged);
            // 
            // LoadMovieEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(460, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 430);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSave);
            this.removePlaylist.Location = new System.Drawing.Point(12, 387);
            this.removePlaylist.Name = "removePlaylist";
            this.removePlaylist.Size = new System.Drawing.Size(136, 33);
            this.removePlaylist.TabIndex = 327;
            this.removePlaylist.Text = "Remove Playlist...";
            this.removePlaylist.Click += new System.EventHandler(this.removePlaylist_Click);
            this.Controls.Add(this.removePlaylist);
            // newPlaylist
            //
            this.newPlaylist.Location = new System.Drawing.Point(338, 45);
            this.newPlaylist.Name = "newPlaylist";
            this.newPlaylist.Size = new System.Drawing.Size(113, 27);
            this.newPlaylist.TabIndex = 326;
            this.newPlaylist.Text = "New Playlist...";
            this.newPlaylist.Click += new System.EventHandler(this.newPlaylist_Click);
            this.Controls.Add(this.newPlaylist);
            // moviePlaylistsFrame
            this.moviePlaylistsFrame.Name = "moviePlaylistsFrame";
            this.moviePlaylistsFrame.Location = new System.Drawing.Point(12, 46);
            this.moviePlaylistsFrame.Size = new System.Drawing.Size(318, 25);
            this.moviePlaylistsFrame.TabIndex = 325;
            this.moviePlaylists.Size = new System.Drawing.Size(318, 21);
            this.moviePlaylistsFrame.Controls.Add(this.moviePlaylists);
            this.Controls.Add(this.moviePlaylistsFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "LoadMovieEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loadscreen Playlist Editor";
            this.groupBox3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.movieListFrame.ResumeLayout(false);
            this.movieListFrame.PerformLayout();
            this.moviePlaylistsFrame.ResumeLayout(false);
            this.moviePlaylistsFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame movieListFrame;
        private OpenCAGE.Theming.OCInputFrame moviePlaylistsFrame;
        private OpenCAGE.Theming.OCButton newPlaylist;
        private OpenCAGE.Theming.OCButton removePlaylist;
        private OpenCAGE.Theming.OCButton btnSave;
        private OpenCAGE.Theming.OCComboBox moviePlaylists;
        private System.Windows.Forms.GroupBox groupBox1;
        private OpenCAGE.Theming.OCButton addMovie;
        private OpenCAGE.Theming.OCButton removeMovie;
        private System.Windows.Forms.GroupBox groupBox3;
        private OpenCAGE.Theming.OCButton moveMovieDown;
        private OpenCAGE.Theming.OCButton moveMovieUp;
        private System.Windows.Forms.ListView movieList;
        private System.Windows.Forms.ColumnHeader funcHeader;
        private System.Windows.Forms.ColumnHeader inheritHeader;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private OpenCAGE.Theming.OCCheckBox endWhenLoaded;
        private OpenCAGE.Theming.OCCheckBox loop;
        private OpenCAGE.Theming.OCCheckBox allowSkip;
        private OpenCAGE.Theming.OCCheckBox shuffle;
    }
}
