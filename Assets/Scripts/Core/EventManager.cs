using System;
using System.Collections.Generic;

namespace CyberpunkAction.Core
{
    public static class EventManager
    {
        private static readonly Dictionary<string, Delegate> eventDictionary = new Dictionary<string, Delegate>();

        public static void Subscribe<T>(string eventName, Action<T> listener)
        {
            if (!eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                eventDictionary[eventName] = listener;
            }
            else
            {
                eventDictionary[eventName] = Delegate.Combine(existingDelegate, listener);
            }
        }

        public static void Subscribe(string eventName, Action listener)
        {
            if (!eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                eventDictionary[eventName] = listener;
            }
            else
            {
                eventDictionary[eventName] = Delegate.Combine(existingDelegate, listener);
            }
        }

        public static void Unsubscribe<T>(string eventName, Action<T> listener)
        {
            if (eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                Delegate newDelegate = Delegate.Remove(existingDelegate, listener);
                if (newDelegate == null)
                {
                    eventDictionary.Remove(eventName);
                }
                else
                {
                    eventDictionary[eventName] = newDelegate;
                }
            }
        }

        public static void Unsubscribe(string eventName, Action listener)
        {
            if (eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                Delegate newDelegate = Delegate.Remove(existingDelegate, listener);
                if (newDelegate == null)
                {
                    eventDictionary.Remove(eventName);
                }
                else
                {
                    eventDictionary[eventName] = newDelegate;
                }
            }
        }

        public static void TriggerEvent<T>(string eventName, T arg)
        {
            if (eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                (existingDelegate as Action<T>)?.Invoke(arg);
            }
        }

        public static void TriggerEvent(string eventName)
        {
            if (eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                (existingDelegate as Action)?.Invoke();
            }
        }

        public static void ClearAllEvents()
        {
            eventDictionary.Clear();
        }
    }

    public static class EventNames
    {
        public const string PlayerDamaged = "PlayerDamaged";
        public const string PlayerHealed = "PlayerHealed";
        public const string PlayerEnergyChanged = "PlayerEnergyChanged";
        public const string PlayerDied = "PlayerDied";
        
        public const string EnemyDamaged = "EnemyDamaged";
        public const string EnemyDied = "EnemyDied";
        
        public const string SkillUsed = "SkillUsed";
        public const string SkillCooldownUpdated = "SkillCooldownUpdated";
        
        public const string ItemCollected = "ItemCollected";
        public const string ChestOpened = "ChestOpened";
        
        public const string GamePaused = "GamePaused";
        public const string GameResumed = "GameResumed";
        
        public const string LevelStarted = "LevelStarted";
        public const string LevelCompleted = "LevelCompleted";
        
        public const string CreditsChanged = "CreditsChanged";
        public const string EquipmentChanged = "EquipmentChanged";
    }
}
