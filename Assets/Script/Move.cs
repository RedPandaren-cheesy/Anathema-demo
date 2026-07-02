using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.IO;

public class Move : MonoBehaviour
{
    public AudioSource audioSource;
    public int recources;
    public GameObject Light;

    public GameObject interaction;
    public GameObject deathMenu;
    public Animator hint;
    public Text textHint;
    public Player player;
    
    public int speed;
    public int hp;
    private int maxHp = 200;
    public int xp;
    [SerializeField] public int needXp = 50;
    public int coin;
    public int level = 1;

    public bool hide;
    public bool blocked = true;
    public bool firstTime;
    public bool[] locations;
    //0 - хаб
    //1 - затопленный порт
    //2 - заросший оазис
    //3 - окровавленная тропа
    //4 - арканитовая пещера
    public bool maxLight;
    public bool book;
    public bool fencing = true;
    public bool lizardkey;
    public bool Amphibianbag;
    public bool arcana;
    public bool storageKey;
    public bool firstQuestHasPlayed;
    //public int[] ritualSircle;
    // 0 - максимальная стамина
    // 1 - максимальная аркана
    // 2 - очко навыков
    // 3 - пассивный навык

    public List<Quest> activeQuests = new List<Quest>();

    public SkillTreeManager skillTreeManager;

    public DialogSaver dialogSaver;
    public Animator levelUpHint;
    [SerializeField]public GameObject Battle;
    public SpriteRenderer spriterenderer;
    public Transform maincamera;
    public Animator animator;
    public Transform lastCampfire;
    public Slider xpslider;
    public Slider hpslider;
    public Text xpText;
    public Text hpText;
    public MainCameraa mainCameraa;

    //public Light2D pointLight;
    public void EndQuest()
    {
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.IsReached() && quest.returnQuest)
            {
                quest.returnQuest = false;
                xp += quest.xpReward;
                coin += quest.goldReward;
                quest.Complete();
                quest.isActive = false;
            }
        }
    }
    private void Awake()
    {
        dialogSaver = GetComponent<DialogSaver>();
        player.currentSaveSlot = PlayerPrefs.GetInt("SaveSlot");
        if(SceneManager.GetActiveScene().buildIndex != 0)
        {
            player.LoadPlayer();
        }
        player.sceneid = SceneManager.GetActiveScene().buildIndex;
    }
    void Start()
    {
        foreach (Quest quest in activeQuests)
        {
            if (quest.goal.goalType == GoalType.Find)
            {
                quest.returnQuest = false;
                xp += quest.xpReward;
                coin += quest.goldReward;
                quest.Complete();
                quest.isActive = false;
            }
        }
        Vector3 vectorNull = new Vector3(0,0,0);
        if (player.campfire != vectorNull && SceneManager.GetActiveScene().buildIndex != 2)
        {
            if(player.previousSceneid != 0 && player.previousSceneid != SceneManager.GetActiveScene().buildIndex)
            {

            }
            else
            {
                transform.position = player.campfire;
            }
        }
        else
        {
            //Debug.Log("LastCampfire is null!");
        }
        mainCameraa = FindObjectOfType<MainCameraa>();
        if (mainCameraa.firstTime && player.sceneid == 2)
        {
            transform.position = mainCameraa.teleportObject.transform.position;
        }
        hint.gameObject.SetActive(true);
    }
    void Update()
    {
        if (recources > 4)
        {
            recources = 4;
        }
        if (maxLight)
        {
            Light.gameObject.SetActive(true);
        }
        hpText.text = hp.ToString() + " оз";
        xpText.text = xp.ToString() + " опыта";
        if(hp >= maxHp)
        {
            hp = maxHp;
        }
        if(hp <= 0)
        {
            player.hp = 1;
            mainCameraa.StartFade();
            blocked = true;
            animator.SetTrigger("Death");
            StartCoroutine(Death());
        }
        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            foreach (Quest quest in activeQuests)
            {
                if (quest.isActive)
                {
                    quest.goal.FindLocation();
                }
            }
        }
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.IsReached())
            {
                quest.returnQuest = true;
            }
        }
        // spriterenderer.flipX = false;
        xpslider.value = xp;
        xpslider.maxValue = needXp;
        hpslider.value = hp;

        animator.SetBool("PRunUP", false);
        animator.SetBool("PRunDOWN", false);
        animator.SetBool("PRunRIGHT", false);
        if(blocked == false)
        {
            xpslider.gameObject.SetActive(true);
            hpslider.gameObject.SetActive(true);
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            if (Input.GetKey(KeyCode.A))
            {
                spriterenderer.flipX = true;
                animator.SetBool("PRunRIGHT", true);
                transform.Translate(Vector2.left * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.D))
            {
                spriterenderer.flipX = false;
                animator.SetBool("PRunRIGHT", true);
                transform.Translate(Vector2.right * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.W))
            {
                //spriterenderer.flipX = false;
                if (!state.IsName("PRunRIGHT"))
                {
                    animator.SetBool("PRunUP", true);
                }
                transform.Translate(Vector2.up * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.S))
            {
                //spriterenderer.flipX = false;
                if (!state.IsName("PRunRIGHT"))
                {
                    animator.SetBool("PRunDOWN", true);
                }
                transform.Translate(Vector2.down * speed * Time.deltaTime);
            }
        }
        else
        {
            xpslider.gameObject.SetActive(false);
            hpslider.gameObject.SetActive(false);
        }
        if (xp >= needXp)
        {
            LevelUP();
        }
    }
    public void WakeUp()
    {
        blocked = true;
        animator.SetBool("AreSleep", false);
        StartCoroutine(WaitForWakeUpEnd());
    }
    IEnumerator WaitForWakeUpEnd()
    {
        yield return new WaitForSeconds(10f);
        blocked = false;
        mainCameraa.zoom = false;
    }
    public void Sleep()
    {
        animator.SetBool("AreSleep",true);
    }
    private bool xpOneTime = true;
    public void GiveXP(int XP)
    {
        if(xpOneTime)
        {
            xp += XP;
            xpOneTime = false;
        }
    }
    public void LevelUP()
    {
        levelUpHint.SetTrigger("LevelUp");
        level += 1;
        skillTreeManager.avaiblePoints += 1;
        xp -= needXp;
        needXp += needXp/3;
    }
    public void QuestComplete()
    {
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.goalType == GoalType.Gathering)
            {
                quest.goal.currentAmount += 1;
            }
        }
    }
    public void QuestCompletee()
    {
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.goalType == GoalType.Find)
            {
                quest.goal.currentAmount += 1;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Door") && storageKey)
        {
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Explosion"))
        {
            hp -= 40;
        }
        if (collision.gameObject.CompareTag("DoorLocked") && lizardkey)
        {
            audioSource.Play();
            Destroy(collision.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interaction"))
        {
            hint.SetTrigger("end");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interaction"))
        {
            hint.gameObject.SetActive(true);
            hint.SetTrigger("HintTrigger");
            textHint.text = "F - что-бы взаимодеймствовать";
        }
        if (collision.gameObject.CompareTag("Coin"))
        {
            coin += 20;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Heal"))
        {
            hp += 20;
        }
        if (collision.gameObject.CompareTag("QuestItem"))
        {
            foreach (Quest quest in activeQuests)
            {
                if (quest.isActive && quest.goal.goalType == GoalType.Gathering)
                {
                    quest.goal.currentAmount += 1;
                }
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("ArtifactItem"))
        {
            foreach (Quest quest in activeQuests)
            {
                if (quest.isActive && quest.goal.goalType == GoalType.Artifact)
                {
                    quest.goal.currentAmount += 1;
                }
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("recources"))
        {
            recources += 1;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.CompareTag("Point"))
        {
            maincamera.transform.position = Vector3.MoveTowards(collision.transform.position, collision.transform.position, speed * Time.deltaTime);
        }
        if (collision.gameObject.CompareTag("DoorLocked") && lizardkey)
        {
            audioSource.Play();
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("EnemyPatrol"))
        {
            hint.SetTrigger("OnlyOne");
            textHint.text = "столкновение";
            blocked = true;
            StartCoroutine(WaitForBatle());
        }
    }
    IEnumerator Death()
    {
        yield return new WaitForSeconds(2f);
        deathMenu.SetActive(true);
    }
    IEnumerator WaitForBatle()
    {
        yield return new WaitForSeconds(1.49f);
        hint.SetTrigger("end");

        blocked = false;
        Battle.SetActive(true);
    }
}
