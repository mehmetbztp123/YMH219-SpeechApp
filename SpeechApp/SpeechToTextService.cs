using System;
using System.IO;
using NAudio.Wave;
using Vosk;

namespace SpeechApp
{
    public class SpeechToTextService
    {
        private Model model;
        private VoskRecognizer recognizer;
        private WaveIn waveIn;
        private object lockObject = new object(); // Aynı anda iki thread'in Vosk'u kullanmasını engeller

        public bool IsListening { get; set; }

        // Bir cümle tanındığında Form'a haber verir
        public event EventHandler<string> TextRecognized;

        public bool LoadModel(string modelPath)
        {
            if (Directory.Exists(modelPath) == false)
            {
                return false;
            }

            model = new Model(modelPath);
            recognizer = new VoskRecognizer(model, 16000.0f);
            return true;
        }

        public bool IsModelLoaded()
        {
            return model != null;
        }

        public bool HasMicrophone()
        {
            return WaveIn.DeviceCount > 0;
        }

        public void StartListening()
        {
            waveIn = new WaveIn();
            waveIn.DeviceNumber = -1; // -1 = Windows'un varsayılan mikrofonu
            waveIn.WaveFormat = new WaveFormat(16000, 1); // 16 kHz, mono
            waveIn.DataAvailable += WaveIn_DataAvailable;
            waveIn.StartRecording();    
            IsListening = true;
        }

        public void StopListening()
        {
            if (IsListening == false)
            {
                return;
            }

            IsListening = false;
            waveIn.StopRecording();
            waveIn.Dispose();
            waveIn = null;

            // Son söylenen kısmı da al
            string text;
            lock (lockObject)
            {
                text = GetTextFromResult(recognizer.FinalResult());
            }

            if (text != "")
            {
                OnTextRecognized(text);
            }
        }

        // Mikrofondan ses verisi geldikçe çalışır (arka plandaki bir thread'de)
        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            if (IsListening == false)
            {
                return;
            }

            string text = "";
            lock (lockObject)
            {
                // true dönerse bir cümle tamamlanmıştır
                if (recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                {
                    text = GetTextFromResult(recognizer.Result());
                }
            }

            if (text != "")
            {
                OnTextRecognized(text);
            }
        }

        // Vosk sonucu şu şekilde gelir:  { "text" : "merhaba nasılsın" }
        // Bu metot tırnak içindeki yazıyı alır
        private string GetTextFromResult(string result)
        {
            int start = result.IndexOf(": \"");
            if (start == -1)
            {
                return "";
            }

            start = start + 3;
            int end = result.LastIndexOf("\"");
            if (end <= start)
            {
                return "";
            }

            return result.Substring(start, end - start);
        }

        private void OnTextRecognized(string text)
        {
            if (TextRecognized != null)
            {
                TextRecognized(this, text);
            }
        }
    }
}