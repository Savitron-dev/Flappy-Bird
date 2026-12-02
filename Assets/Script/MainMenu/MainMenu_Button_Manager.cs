using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu_Button_Manager : MonoBehaviour
{
    public GameObject play;
    public GameObject option;
    public GameObject optionPanel;
    public GameObject setting;
    public GameObject quit;
    public GameObject music;
    public GameObject musicOn;
    public GameObject musicOff;
    public GameObject soundOn;
    public GameObject soundOff;
    public AudioSource click;
    public AudioSource bgm;
    
    private void Start()
    {
        bool isMusicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        bgm.mute = isMusicMuted;
        bool isSFXMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;
        click.mute = isSFXMuted;
    }
    public void Play() 
    {
        Audio_Manager.instance.PlayButtonClick();
        SceneManager.LoadSceneAsync("Game");
    }
    public void Setting() 
    {
        Audio_Manager.instance.PlayButtonClick();
        play.SetActive(false);        
        music.SetActive(true);
    }
    public void Option()
    {
        Audio_Manager.instance.PlayButtonClick();
        play.SetActive(false);        
        optionPanel.SetActive(true);        
    }
    public void Menu()
    {
        Audio_Manager.instance.PlayButtonClick();
        play.SetActive(true);
        optionPanel.SetActive(false);
        music.SetActive(false);
    }
    public void Quit() 
    {
        Audio_Manager.instance.PlayButtonClick();
        Application.Quit();
    }
    public void MusicOn()
    {
        Audio_Manager.instance.PlayButtonClick();
        bgm.mute = false;
        PlayerPrefs.GetInt("SFXMuted", 1);
        musicOn.SetActive(true);
        musicOff.SetActive(false);
    }
    public void MusicOff()
    {
        Audio_Manager.instance.PlayButtonClick();
        bgm.mute = true;
        musicOn.SetActive(false);
        musicOff.SetActive(true);
    }
    public void SoundOn()
    {
        Audio_Manager.instance.PlayButtonClick();
        soundOn.SetActive(true);
        soundOff.SetActive(false);
        Audio_Manager.instance.ToggleSFX();
    }
    public void SoundOff()
    {
        Audio_Manager.instance.PlayButtonClick();
        Audio_Manager.instance.ToggleSFX();
        soundOn.SetActive(false);
        soundOff.SetActive(true);
    }
}