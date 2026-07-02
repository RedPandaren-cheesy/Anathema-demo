using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Animator fade;
    public Animator book;
    public Slider[] slider;
    public Slider[] brightnessSlider;
    public Image screen;
    public AudioSource battleSource;
    public AudioSource source;
    public Text[] textMenu;
    public GameObject[] closedWindows;
    public Text[] levelSkill;
    public Text textResource;
    public int id;
    public Animator deathMenuAnim;
    public GameObject startPmenu;
    public GameObject Pmenu;
    public GameObject conversation;
    public Move player;
    private bool clash = true;
    public bool start;
    public Journal note;
    public bool fastOpen;
    public void Update()
    {
        if (player.activeQuests.Any(v => v.isActive))
        {
            for (byte i = 0; i < player.activeQuests.Count; i++)
            {
                note.titleText = player.activeQuests[i].title;
                note.descriptionText = player.activeQuests[i].description;
                note.progress = "Нужно: " + player.activeQuests[i].goal.currentAmount.ToString() + "/" + player.activeQuests[i].goal.requiredAmount.ToString();
                note.goldReward = player.activeQuests[i].goldReward;
                note.xpReward = player.activeQuests[i].xpReward;
                note.gameObject.SetActive(true);
                note.gameObject.SetActive(true);
            }
        }
        else if (player.activeQuests.Any(v => v.returnQuest))
        {
            note.progress = "Выполнено";
        }
        else if (player.activeQuests.All(v => v.isActive == false))
        {
            note.titleText = "Отсутсвует";
            note.descriptionText = null;
            note.progress = null;
            note.goldReward = 0;
            note.gameObject.SetActive(false);
            note.gameObject.SetActive(false);
        }
        if (Pmenu.activeSelf == false && startPmenu.activeSelf == false)
        {
            Time.timeScale = 1;
        }
        if (player.Battle.activeSelf)
        {
            source.mute = true;
        }
        else
        {
            source.mute = false;
        }
        if (levelSkill.Length > 0)
        {
            levelSkill[0].text = "Уровень: " + player.player.level[0].ToString();
            levelSkill[1].text = "Уровень: " + player.player.level[1].ToString();
            levelSkill[2].text = "Уровень: " + player.player.level[2].ToString();
            levelSkill[3].text = "Уровень: " + player.player.level[3].ToString();
        }
        if (player.Amphibianbag)
        {
            closedWindows[0].SetActive(false);
        }
        if (player.lizardkey)
        {
            closedWindows[1].SetActive(false);
        }
        if (player.arcana)
        {
            closedWindows[2].SetActive(false);
            closedWindows[3].SetActive(false);
        }
        if (textMenu.Length > 0)
        {
            textMenu[0].text = "Опыт: " + player.xp.ToString();
            textMenu[1].text = "Уровень: " + player.level.ToString();
            textMenu[2].text = "Серебрянных: " + player.coin.ToString();
            textMenu[3].text = "Ресурсы: " + player.recources.ToString();
            textMenu[4].text = "ОЗ: " + player.hp.ToString();
            textMenu[5].text = "Урон :" + player.player.dmg.ToString();
        }
        if (start && Input.GetKeyUp(KeyCode.Space))
        {
            SceneManager.LoadScene(1);
        }
        if (Input.GetKeyUp(KeyCode.Escape) || Input.GetKeyUp(KeyCode.BackQuote))
        {
            Pause();
        }
        if (book != null)
        {
            if (textResource != null)
            {
                textResource.text = player.recources.ToString();
            }
            if (player.textHint.text == "столкновение" && clash == true)
            {
                fade.gameObject.SetActive(true);
                //fade.SetTrigger("BattleFade");
            }
        }
    }
    private void Start()
    {
        Screen.SetResolution(1920, 1080, true); // или false — если без фуллскрина
        //resolutions = Screen.resolutions;
        //resolutionDropdown[0].ClearOptions();
        //resolutionDropdown[1].ClearOptions();
        List<string> options = new List<string>();
        //for (int i = 0; i < resolutions.Length; i++)
        {
            //string option = resolutions[i].width + "x" + resolutions[i].height;
            //options.Add(option);
        }
        //resolutionDropdown[0].AddOptions(options);
        //resolutionDropdown[1].AddOptions(options);

        // Загрузка сохранённых настроек
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        float brightness = PlayerPrefs.GetFloat("Brightness", 0.5f);
        //int resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", resolutions.Length - 1);
        bool isFullScreen = PlayerPrefs.GetInt("FullScreen", 1) == 1;
        fastOpen = PlayerPrefs.GetInt("FastOpen", 0) == 1;
        if (player.book)
        {
            slider[0].value = volume;
            brightnessSlider[0].value = brightness;
        }
        else
        {
            slider[1].value = volume;
            brightnessSlider[1].value = brightness;
        }
        source.volume = volume;
        battleSource.volume = volume;

        Color col = screen.color;
        col.a = 1f - brightness;
        screen.color = col;

        //resolutionDropdown[0].value = resolutionIndex;
        //resolutionDropdown[1].value = resolutionIndex;
        //resolutionDropdown[0].RefreshShownValue();
        //resolutionDropdown[1].RefreshShownValue();

        //Resolution res = resolutions[resolutionIndex];
        //Screen.SetResolution(res.width, res.height, isFullScreen);
    }
    public void changeVolume()
    {
        if (source != null)
        {
            float volume = player.book ? slider[0].value : slider[1].value;
            source.volume = volume;
            battleSource.volume = volume;
            PlayerPrefs.SetFloat("Volume", volume);
        }
    }

    public void changeBrightness()
    {
        float value = player.book ? brightnessSlider[0].value : brightnessSlider[1].value;
        Color color = screen.color;
        color.a = 1f - value;
        if (color.a > 0.8f) color.a = 0.8f;
        screen.color = color;

        PlayerPrefs.SetFloat("Brightness", value);
    }

    //public void SetResolution(int resolutionIndex)
    //{
    //Resolution resolution = resolutions[resolutionIndex];
    //Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

    //PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
    //}

    public void SetFullScreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;
        PlayerPrefs.SetInt("FullScreen", fullscreen ? 1 : 0);
    }
    public void SetFastOpen(bool fastopen)
    {
        fastOpen = fastopen;
        PlayerPrefs.SetInt("FastOpen", fastopen ? 1 : 0);
    }
    public void Exit()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0 && SceneManager.GetActiveScene().buildIndex != 7)
        {
            player.player.SavePlayer();
        }
        Application.Quit();
    }
    public void StartGame()
    {
        if(player.player.sceneid > 1)
        {
            fade.SetTrigger("ToFade");
            id = player.player.sceneid;
            StartCoroutine(Fade());
        }
        else
        {
            fade.SetTrigger("StartFade");
            StartCoroutine(WaitForStart());
        }
    }
    public void SceneLoad(int Sceneid)
    {
        if(SceneManager.GetActiveScene().buildIndex != 7)
        {
            player.player.SavePlayer();
            id = Sceneid;
        }
        //deathMenuAnim.SetTrigger("DeathActive");
        fade.SetTrigger("ToFade");
        Time.timeScale = 1;
        StartCoroutine(Fade());
    }
    public void Pause()
    {
        if (Pmenu.activeSelf || startPmenu.activeSelf)
        {
            Time.timeScale = 1;
            if (player.book)
            {
                if (fastOpen)
                {
                    book.gameObject.SetActive(false);
                    //book.SetBool("Default", true);
                }
                else
                {
                    book.SetBool("Default", false);
                    book.SetTrigger("Close");
                }
            }
            else
            {
                startPmenu.SetActive(false);
            }
            StartCoroutine(BookEnum());
        }
        else
        {
            if (player.book)
            {
                Pmenu.SetActive(true);
                if(fastOpen)
                {
                    book.SetBool("Default", true);
                }
                else
                {
                    book.SetTrigger("Open");
                }
                StartCoroutine(OpenEnum());
            }
            else
            {
                startPmenu.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
    //Функции журнала
    public GameObject[] journalWindows;
    //0 - настройки
    //1 - карта
    //2 - задачи
    //3 - справочник
    //4 - дерево манёвров
    //5 - дерево арканы
    public void OpenWindow(int window)
    {
        Time.timeScale = 1;
        if (player.book)
        {
            book.SetBool("Default", false);
            book.SetTrigger("NextPage");
        }
        StartCoroutine(NextPage(window));
        ActivateOnlyOne(window);
    }

    public void ActivateOnlyOne(int indexToActivate)
    {
        for (int i = 0; i < journalWindows.Length; i++)
        {
            journalWindows[i].SetActive(i == indexToActivate);
        }
    }
    IEnumerator WaitForStart()
    {
        yield return new WaitForSeconds(7f);
        start = true;
    }
    IEnumerator NextPage(int indexToActivate)
    {
        yield return new WaitForSeconds(1.35f);
        book.SetBool("Default", true);
        for (int i = 0; i < journalWindows.Length; i++)
        {
            //journalWindows[i].SetActive(i == indexToActivate);
        }
        Time.timeScale = 0;
    }
    //
    public void Restart()
    {
        Time.timeScale = 1;
        fade.SetTrigger("ToFade");
        deathMenuAnim.SetTrigger("DeathActive");
        StartCoroutine(RestartEnum());
    }
    IEnumerator RestartEnum()
    {
        yield return new WaitForSeconds(3f);
        player.hp = player.player.maxhp;
        player.recources = 0;
        player.player.SavePlayer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    IEnumerator Fade()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(id);
    }
    IEnumerator BookEnum()
    {
        yield return new WaitForSeconds(2f);
        Pmenu.SetActive(false);
    }
    IEnumerator OpenEnum()
    {
        yield return new WaitForSeconds(2f);
        book.SetBool("Default", true);
        Time.timeScale = 0;
    }
}
