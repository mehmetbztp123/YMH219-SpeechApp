using System.Speech.Synthesis;

namespace SpeechApp
{
    public class TextToSpeechService
    {
        private SpeechSynthesizer synth;

        public TextToSpeechService()
        {
            synth = new SpeechSynthesizer();
            synth.SetOutputToDefaultAudioDevice();
        }

        public void Speak(string text)
        {
            Stop();
            synth.SpeakAsync(text);
        }

        public void Pause()
        {
            if (synth.State == SynthesizerState.Speaking)
            {
                synth.Pause();
            }
        }

        public void Resume()
        {
            if (synth.State == SynthesizerState.Paused)
            {
                synth.Resume();
            }
        }

        public void Stop()
        {
            // Duraklatılmışsa önce devam ettirilir, sonra durdurulur
            if (synth.State == SynthesizerState.Paused)
            {
                synth.Resume();
            }
            synth.SpeakAsyncCancelAll();
        }

        public bool IsSpeaking()
        {
            return synth.State == SynthesizerState.Speaking;
        }

        public bool IsPaused()
        {
            return synth.State == SynthesizerState.Paused;
        }
    }
}