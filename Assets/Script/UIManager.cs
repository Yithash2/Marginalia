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
    
    [SerializeField] private GameObject DrolleryPanel;

    [SerializeField] private HoverText hoverText;

    public GraphicRaycaster graphicRaycaster;
    public EventSystem EventSystem;

    [SerializeField] private Animator animator;
     
    [SerializeField] private TextMeshProUGUI DrolleryNameTMP;
    [SerializeField] private TextMeshProUGUI DrolleryEnergyTMP;
    [SerializeField] private TextMeshProUGUI DrolleryLifeTMP;
    [SerializeField] private TextMeshProUGUI DrolleryRoleTMP;
    [SerializeField] private Slider DrolleryEnergySlider;
    [SerializeField] private Slider DrolleryLifeSlider;

    [SerializeField] private Button PaperPickerButton;
    [SerializeField] private Button InkMakerButton;
    [SerializeField] private Button PigmentCrusherButton;
    [SerializeField] private Button BuilderButton;

    [SerializeField] private List<Building> BuildingPrefab;

    [SerializeField] private List<Button> buildButton;

    [SerializeField] private TextMeshProUGUI LetterTMP;
    [SerializeField] private TextMeshProUGUI InkTMP;
    [SerializeField] private TextMeshProUGUI PigmentTMP;
    [SerializeField] private TextMeshProUGUI DrolleryCountTMP;

    [SerializeField] private TextMeshProUGUI AvancementTMP;
    [SerializeField] private Slider AvancementSlider;
    
    [SerializeField] private TextMeshProUGUI DayTMP;
    [SerializeField] private Slider DaySlider;

	[SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup masterVolume;
    [SerializeField] private AudioMixerGroup sfxVolume;
    [SerializeField] private AudioMixerGroup musicVolume;

    [Serializable]
    private struct TimeScale
    {
        public Button Btn;
        public float Scale;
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
                RessourceManager.Instance.HasEnoughToBuild(BuildingPrefab[i].RessourcesNeeded);
        }

        AvancementSlider.value = GameManager.Instance.Avancement / 100;
        AvancementTMP.text = $"Enlumuminiure {Mathf.Floor(GameManager.Instance.Avancement)}%";

        DayTMP.text = $"Jour {TimeManager.Instance.CurrentDay}";
        DaySlider.value = TimeManager.Instance.DayCompletion();

        LetterTMP.text = $"{Mathf.Floor(RessourceManager.Instance.Letters)} Lettres";
        InkTMP.text = $"{Mathf.Floor(RessourceManager.Instance.Inks)} Encres";
        PigmentTMP.text = $"{Mathf.Floor(RessourceManager.Instance.Pigments)} Pigments";
        DrolleryCountTMP.text = $"{GameManager.Instance.DrolleryCount} Drôleries";

        if (selected)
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
        DrolleryEnergyTMP.text = $"{Mathf.Floor(selected.currentEnergy)}/100";
        DrolleryLifeTMP.text = $"{selected.currentLifetime}/12";
        string state = selected.CurrentState.ToString();
        DrolleryRoleTMP.text = $"{selected.currentJob.ToString()} - {state}";
        
        DrolleryEnergySlider.value = selected.currentEnergy / 100f;
        DrolleryLifeSlider.value = selected.currentLifetime / 12f;
        
        ActivateAllButtons();
        switch (selected.currentJob)
        {
            
            case DrolleryJob.JobType.Glaneuse:
                PaperPickerButton.interactable = false;
                break;
            case DrolleryJob.JobType.Encreuse :
                InkMakerButton.interactable = false;
                break;
            case DrolleryJob.JobType.Broyeuse :
                PigmentCrusherButton.interactable = false;
                break;
            case DrolleryJob.JobType.Enlumineuse :
                BuilderButton.interactable = false;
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
    
    public void SetSFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value)*20);
        
    }
        
    public void SetMusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value)*20);
    }

    public void MakeSelectedBuilder()
    {
        SelectManager.Instance.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Enlumineuse]);
    }

    public void MakeSelectedInkMaker()
    {
        SelectManager.Instance.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Encreuse]);
    }

    public void MakeSelectedPaperPicker()
    {
        SelectManager.Instance.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Glaneuse]);
    }

    public void MakeSelectedPigmentCrusher()
    {
        SelectManager.Instance.Selected.Learn(DrolleryJob.Jobs[DrolleryJob.JobType.Broyeuse]);
        
    }

    private Drollery selected;
    public void OnNewDrollerySelected(Drollery drollery)
    {
        selected = drollery;
        DrolleryNameTMP.text = drollery.name;

        UpdateSelected();
        
        animator.SetBool("DrollerySelected", true);
    }

    public void OnDrolleryDeselect()
    {
        selected = null;
        animator.SetBool("DrollerySelected", false);
        //DrolleryPanel.SetActive(false);
    }

    public void DeactivateAllButtons()
    {
        PaperPickerButton.interactable = false;
        InkMakerButton.interactable = false;
        PigmentCrusherButton.interactable = false;
        BuilderButton.interactable = false;
    }

    public void ActivateAllButtons()
    {
        PaperPickerButton.interactable = true;
        InkMakerButton.interactable = true;
        PigmentCrusherButton.interactable = true;
        BuilderButton.interactable = true;
    }

    public void SpawnBuilingOfType(int type)
    {
        if (RessourceManager.Instance.HasEnoughToBuild(BuildingPrefab[type].RessourcesNeeded))
        {
            GameManager.Instance.IsBuilding = true;
            var go = Instantiate(BuildingPrefab[type].prefab);
            if(PlacementManager.Instance.CurrentObjectInHand)
                Destroy(PlacementManager.Instance.CurrentObjectInHand.gameObject);
            PlacementManager.Instance.CurrentObjectInHand = go.GetComponent<Building>();
            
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

    public void ChangeTimeRate(int current)
    {
        Time.timeScale = timeScaleButton[current].Scale;
        foreach (var btn in timeScaleButton)
        {
            btn.Btn.interactable = true;
        }
        timeScaleButton[current].Btn.interactable = false;
    }
}
