using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelUpManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private PlayerLoadout playerLoadout;

    [Header("Level Up Pool")]
    [SerializeField] private List<LevelUpItemData> availableItems = new();
    [SerializeField] private int choicesCount = 3;

    public event Action<IReadOnlyList<LevelUpOption>> OnLevelUpStarted;
    public event Action OnLevelUpFinished;

    public IReadOnlyList<LevelUpOption> CurrentOptions => currentOptions;
    public bool IsLevelUpActive { get; private set; }

    private List<LevelUpOption> currentOptions = new();

    private int pendingLevelUps;
    private bool gamePaused;

    private void OnEnable()
    {
        if (playerExperience != null)
        {
            playerExperience.OnLevelUp += HandleLevelUp;
        }
    }

    private void OnDisable()
    {
        if (playerExperience != null)
        {
            playerExperience.OnLevelUp -= HandleLevelUp;
        }

        if (gamePaused)
        {
            ResumeGame();
        }
    }

    private void HandleLevelUp(int level)
    {
        pendingLevelUps++;

        if (!IsLevelUpActive)
        {
            StartNextLevelUp();
        }
    }

    private void StartNextLevelUp()
    {
        if (pendingLevelUps <= 0)
        {
            FinishLevelUps();
            return;
        }

        currentOptions = GetRandomOptions(choicesCount);

        // If everything is already at max level, there is nothing left to offer.
        if (currentOptions.Count == 0)
        {
            pendingLevelUps--;
            StartNextLevelUp();
            return;
        }

        IsLevelUpActive = true;

        PauseGame();

        OnLevelUpStarted?.Invoke(currentOptions);
    }

    public void SelectOption(int index)
    {
        if (!IsLevelUpActive)
            return;

        if (index < 0 || index >= currentOptions.Count)
            return;

        LevelUpOption selectedOption = currentOptions[index];

        if (playerLoadout != null)
        {
            playerLoadout.AddOrUpgrade(selectedOption.Item);
        }

        pendingLevelUps--;

        IsLevelUpActive = false;
        currentOptions.Clear();

        if (pendingLevelUps > 0)
        {
            StartNextLevelUp();
        }
        else
        {
            FinishLevelUps();
        }
    }

    private List<LevelUpOption> GetEligibleOptions()
    {
        List<LevelUpOption> options = new();
        if (playerLoadout == null)
            return options;

        HashSet<LevelUpItemData> processedItems = new();

        foreach (LevelUpItemData item in availableItems)
        {
            if (item == null)
                continue;

            // Guard against the same ScriptableObject being listed multiple times.
            if (!processedItems.Add(item))
                continue;

            int currentLevel = playerLoadout.GetLevel(item);

            // Player already owns this item.
            if (currentLevel > 0)
            {
                if (currentLevel < item.MaxLevel)
                {
                    options.Add(
                        new LevelUpOption(item, currentLevel)
                    );
                }

                continue;
            }

            // Player does not own this item yet.
            switch (item.ItemType)
            {
                case ItemType.Weapon:
                    if (playerLoadout.WeaponCount < playerLoadout.MaxWeapons)
                    {
                        options.Add(
                            new LevelUpOption(item, 0)
                        );
                    }

                    break;

                case ItemType.Passive:
                    if (playerLoadout.PassiveCount < playerLoadout.MaxPassives)
                    {
                        options.Add(
                            new LevelUpOption(item, 0)
                        );
                    }

                    break;
            }
        }

        return options;
    }

    private List<LevelUpOption> GetRandomOptions(int count)
    {
        List<LevelUpOption> options = GetEligibleOptions();

        // Partial Fisher-Yates shuffle: only shuffle as many slots as needed.
        int numberOfChoices = Mathf.Min(count, options.Count);

        for (int i = 0; i < numberOfChoices; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, options.Count);

            (options[i], options[randomIndex]) =
                (options[randomIndex], options[i]);
        }

        return options.GetRange(0, numberOfChoices);
    }

    private void PauseGame()
    {
        if (gamePaused)
            return;

        GameTimeManager.SetPaused(TimePauseReason.LevelUp, true);
        gamePaused = true;
    }

    private void ResumeGame()
    {
        if (!gamePaused)
            return;

        GameTimeManager.SetPaused(TimePauseReason.LevelUp, false);
        gamePaused = false;
    }

    private void FinishLevelUps()
    {
        IsLevelUpActive = false;
        currentOptions.Clear();

        ResumeGame();

        OnLevelUpFinished?.Invoke();
    }
}
