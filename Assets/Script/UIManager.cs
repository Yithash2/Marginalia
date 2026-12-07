using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance{
        get;
        protected set;
    }
    
    private void Awake()
    {
        if (Instance != this && Instance !=  null)
        {
            DestroyImmediate(this.gameObject);
        }

        Instance = this;
    }
    
    [SerializeField] private GameObject drolleryPanel;

    [SerializeField] private HoverText hoverText;

    public GraphicRaycaster graphicRaycaster;
    public EventSystem eventSystem;

    [SerializeField] private Animator animator;
     
    [SerializeField] private TextMeshProUGUI drolleryNameTMP;
    [SerializeField] private TextMeshProUGUI drolleryEnergyTMP;
    [SerializeField] private TextMeshProUGUI drolleryLifeTMP;
    [SerializeField] private TextMeshProUGUI drolleryRoleTMP;
    [SerializeField] private Slider drolleryEnergySlider;
    [SerializeField] private Slider drolleryLifeSlider;

    [SerializeField] private Button paperPickerButton;
    [SerializeField] private Button inkMakerButton;
    [SerializeField] private Button pigmentCrusherButton;
    [SerializeField] private Button builderButton;

    [SerializeField] private List<Building> buildingPrefab;

    [SerializeField] private List<Button> buildButton;

    [SerializeField] private TextMeshProUGUI letterTMP;
    [SerializeField] private TextMeshProUGUI inkTMP;
    [SerializeField] private TextMeshProUGUI pigmentTMP;
    [SerializeField] private TextMeshProUGUI drolleryCountTMP;

    [SerializeField] private TextMeshProUGUI avancementTMP;
    [SerializeField] private Slider avancementSlider;
    
    [SerializeField] private TextMeshProUGUI dayTMP;
    [SerializeField] private Slider daySlider;

	[SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup masterVolume;
    [SerializeField] private AudioMixerGroup sfxVolume;
    [SerializeField] private AudioMixerGroup musicVolume;

    [Serializable]
    private struct TimeScale
    {
        public Button button;
        public float scale;
    }
    
    [SerializeField] private List<TimeScale> timeScaleButton;


    public Action OnTransitionMiddle;
    public void ChangeDayTransition()
    {
        animator.SetTrigger("Transition");
    }

    public void TransitionMiddle()
    {
        OnTransitionMiddle.Invoke();
    }

    public Action OnTransitionEnd;
    public void TransitionEnd()
    {
        OnTransitionEnd.Invoke();
    }
    

    public void Update()
    {
        for (int i = 0; i < buildButton.Count; i++)
        {
            buildButton[i].interactable =
                GameManager.Instance.RessourceManager.HasEnoughToBuild(buildingPrefab[i].RessourcesNeeded);
        }

        avancementSlider.value = GameManager.Instance.Avancement / 100;
        avancementTMP.text = $"Enlumuminiure {Mathf.Floor(GameManager.Instance.Avancement)}%";

        dayTMP.text = $"Jour {GameManager.Instance.TimeManager.CurrentDay}";
        daySlider.value = GameManager.Instance.TimeManager.DayCompletion();

        letterTMP.text = $"{Mathf.Floor(GameManager.Instance.RessourceManager.Letters)} Lettres";
        inkTMP.text = $"{Mathf.Floor(GameManager.Instance.RessourceManager.Inks)} Encres";
        pigmentTMP.text = $"{Mathf.Floor(GameManager.Instance.RessourceManager.Pigments)} Pigments";
        drolleryCountTMP.text = $"{GameManager.Instance.DrolleryCount} Drôleries";

        if (GameManager.Instance.SelectManager.Selected)
        {
            UpdateSelected();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Reset()
    {
        SceneManager.LoadScene(0);
    }

    
    public void SetHoverText(string textName, string text)
    {
        if(!hoverText.IsActive)
            hoverText.Active( textName, text);
    }

    public void DisableHoverText()
    {
        hoverText.Disable();
    }

    public void UpdateSelected()
    {
        var selected = GameManager.Instance.SelectManager.Selected;
        drolleryEnergyTMP.text = $"{Mathf.Floor(selected.currentEnergy)}/100";
        drolleryLifeTMP.text = $"{selected.currentLifetime}/12";
        string state = selected.CurrentState.ToString();
        drolleryRoleTMP.text = $"{selected.currentJob.ToString()} - {state}";
        
        drolleryEnergySlider.value = selected.currentEnergy / 100f;
        drolleryLifeSlider.value = selected.currentLifetime / 12f;
        
        ActivateAllButtons();
        switch (selected.currentJob)
        {
            
            case DrolleryJob.JobType.Glaneuse:
                paperPickerButton.interactable = false;
                break;
            case DrolleryJob.JobType.Encreuse :
                inkMakerButton.interactable = false;
                break;
            case DrolleryJob.JobType.Broyeuse :
                pigmentCrusherButton.interactable = false;
                break;
            case DrolleryJob.JobType.Enlumineuse :
                builderButton.interactable = false;
                break;
        }

        if (!GameManager.Instance.HasSchoolAvailable())
        {
            DeactivateAllButtons();
        }
    }

    public void SetGeneralVolume(float value)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(value)*20);
    }
    
    public void SetSfxVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value)*20);
        
    }
        
    public void SetMusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value)*20);
    }

    public void MakeSelectedBuilder()
    {
        GameManager.Instance.SelectManager.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Enlumineuse]);
    }

    public void MakeSelectedInkMaker()
    {
        GameManager.Instance.SelectManager.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Encreuse]);
    }

    public void MakeSelectedPaperPicker()
    {
        GameManager.Instance.SelectManager.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Glaneuse]);
    }

    public void MakeSelectedPigmentCrusher()
    {
        GameManager.Instance.SelectManager.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Broyeuse]);
        
    }
    public void OnNewDrollerySelected(Drollery drollery)
    {
        drolleryNameTMP.text = drollery.name;

        UpdateSelected();
        
        animator.SetBool("DrollerySelected", true);
    }

    public void OnDrolleryDeselect()
    {
        animator.SetBool("DrollerySelected", false);
        //DrolleryPanel.SetActive(false);
    }

    public void DeactivateAllButtons()
    {
        paperPickerButton.interactable = false;
        inkMakerButton.interactable = false;
        pigmentCrusherButton.interactable = false;
        builderButton.interactable = false;
    }

    public void ActivateAllButtons()
    {
        paperPickerButton.interactable = true;
        inkMakerButton.interactable = true;
        pigmentCrusherButton.interactable = true;
        builderButton.interactable = true;
    }

    public void SpawnBuilingOfType(int type)
    {
        if (GameManager.Instance.RessourceManager.HasEnoughToBuild(buildingPrefab[type].RessourcesNeeded))
        {
            GameManager.Instance.IsBuilding = true;
            var go = Instantiate(buildingPrefab[type].prefab);
            if(GameManager.Instance.PlacementManager.CurrentObjectInHand)
                Destroy(GameManager.Instance.PlacementManager.CurrentObjectInHand.gameObject);
            GameManager.Instance.PlacementManager.CurrentObjectInHand = go.GetComponent<Building>();
        }
    }

    private bool _buildPanelOpen;
    public void BuildPanel()
    {
        _buildPanelOpen = !_buildPanelOpen;
        OpenCloseBuildPanel(_buildPanelOpen);
    }

    private void OpenCloseBuildPanel(bool b)
    {
        animator.SetBool("IsBuilding",b);
    }

    private float _previousValue;
    public void StopTime(bool value)
    {
        if (value)
        {
            _previousValue = Time.timeScale;
        }
        Time.timeScale = value ? 0 : _previousValue;
    }

    public void ChangeTimeRate(int current)
    {
        Time.timeScale = timeScaleButton[current].scale;
        foreach (var btn in timeScaleButton)
        {
            btn.button.interactable = true;
        }
        timeScaleButton[current].button.interactable = false;
    }
}
