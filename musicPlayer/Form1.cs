using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace musicPlayer
{
    public partial class Form1 : Form
    {
        List<Song> songList = new List<Song>();
        Song currentSong;
        Boolean songPaused = false;
        Image playIcon;
        Image pauseIcon;
        public Form1()
        {
            InitializeComponent();
            playIcon = Image.FromFile("Assets/Icons/play.png");
            pauseIcon = Image.FromFile("Assets/Icons/pause.png");
            listBox1.Items.Clear();
            loadSongList();
            populateListBox();
            
            
        }
        //Add the songs to the songList
        private void loadSongList()
        {
            songList.Add(new Song("Ode to Joy", "Beethoven (Originally)", "Assets/Songs/ode.wav"));
            songList.Add(new Song("Pachebel's Canon (Rough)","Pachebel","Assets/Songs/pc.wav"));
            songList.Add(new Song("Pop Goes the Weasle", "IDK", "Assets/Songs/pgtw.wav"));
        }
        //Add the songs to the listBox
        private void populateListBox()
        {
            listBox1.Items.Clear();

            foreach (Song song in songList)
            {
                listBox1.Items.Add(song);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if there already is a song loaded, stop the song and dispose of it.
            if(currentSong != null)
            {
                currentSong.stopSong();
                currentSong.disposeSong();
            }
            currentSong = (Song)listBox1.SelectedItem;
            currentSong.loadSong();
            //call the eventhandler when the event happens in the future.
            currentSong.PlaybackStopped += CurrentSong_PlaybackStopped;
            currentSong.playSong();
            //switch panels from the song selection screen, to the player screen
            tableLayoutPanel1.Visible = false;
            tableLayoutPanel2.Visible = true;
            textBox1.Text = "Now Playing: " + currentSong.songName + " By: " + currentSong.artistName;
            songPaused = false;
            button8.BackgroundImage = pauseIcon;

        }
        //handles the UI behavior when a song is stopped.
        private void CurrentSong_PlaybackStopped(object sender, EventArgs e)
        {
            songPaused = true;
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    button8.BackgroundImage = playIcon;
                }));
            }
            else
            {
                button8.BackgroundImage = playIcon;
            }
        }
        

        private void button9_Click(object sender, EventArgs e)
        {
            //switch from the player screen to the song selection screen.
            tableLayoutPanel2.Visible = false;
            tableLayoutPanel1.Visible = true;
            currentSong.stopSong();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            /*If the past state of the player was not paused, pause the player,
             change the state to paused, and change the icon*/
            if (songPaused == false)
            {
                currentSong.pauseSong();
                songPaused = true;
                button8.BackgroundImage = playIcon;
            }
            //else do the reverse.
            else
            {
                currentSong.playSong();
                songPaused = false;
                button8.BackgroundImage = pauseIcon;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentSong.fifteenForward();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            currentSong.fifteenBack();
            
        }
    }
}
