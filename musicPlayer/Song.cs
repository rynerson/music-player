using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Reflection;
using NAudio.Wave;

namespace musicPlayer
{
    internal class Song
    {
        //create variables for holding song content
        public String artistName { get; set; }
        public String songName { get; set; }
        public String filePath { get; set; }
        //create Naudio variables for holding the input audioFile and the output.
        private AudioFileReader audioFile;
        private WaveOutEvent outputDevice;
        //create an eventHandler for handling the playbackstopped event.
        public event EventHandler PlaybackStopped;

        //constructor
        public Song(string name, string artist, string file)
        {
            artistName = artist;
            filePath = file;
            songName = name;
        }
        //return the songName to the user
        public String getName()
        {
            return songName;
        }
        //load the song
        public void loadSong()
        {
            audioFile = new AudioFileReader(filePath);
            outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.PlaybackStopped += (s, e) =>
            {
                //trigger the event if there are any subscribers
                PlaybackStopped?.Invoke(this, e);
            };


        }
        //play the song
        public void playSong()
        {
            outputDevice.Play();

        }
        //stop the song
        public void stopSong()
        {
            outputDevice.Stop();
        }
        //pause the song
        public void pauseSong()
        {
            outputDevice.Pause();
        }
        //function for going back 15 seconds
        public void fifteenBack()
        {
            if(audioFile != null)
            {
                //set to zero if 15 seconds goes below zero.
                if ((audioFile.CurrentTime - TimeSpan.FromSeconds(15)) < TimeSpan.Zero)
                {
                    audioFile.CurrentTime = TimeSpan.Zero;
                }
                else
                {
                    //subtract 15 seconds from the current time.
                    audioFile.CurrentTime = audioFile.CurrentTime - TimeSpan.FromSeconds(15);
                }
                
                
            }
        }
        //function for fast forwarding fifteen seconds.
        public void fifteenForward()
        {
            if(audioFile != null)
            {
                //if the time is greater than the total time for the song, set the time to total time.
                if (audioFile.CurrentTime + TimeSpan.FromSeconds(15) > audioFile.TotalTime)
                {
                    audioFile.CurrentTime = audioFile.TotalTime;
                }
                else
                {
                    //add fifteen seconds to the current time stamp.
                    audioFile.CurrentTime = audioFile.CurrentTime + TimeSpan.FromSeconds(15);
                }
               
                
            }

        }
        //function for removing old songs
        public void disposeSong()
        {
            outputDevice?.Dispose();
            audioFile?.Dispose();
            outputDevice = null;
            audioFile = null;
        }
        //override the default toString behavior so that it returns the songName instead of the className.
        public override string ToString()
        {
            return songName;
        }
        
    }
}

