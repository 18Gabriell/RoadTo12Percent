using System;
using System.Collections.Generic;
using System.Linq;
using fitness12.Models;

namespace fitness12.Engine
{
    public class GameEngine
    {
        private StoryDefinition? _story;
        private Dictionary<string, StoryBlock> _blockMap = new();
        private Dictionary<string, double> _state = new();

        public StoryBlock? CurrentBlock { get; private set; }
        public bool IsGameOver { get; private set; }
        public string GameOverMessage { get; private set; } = "";
        public string StoryTitle { get; private set; } = "";

        public void LoadStory(StoryDefinition story)
        {
            _story = story;
            StoryTitle = story.Title;
            _blockMap = story.Blocks.ToDictionary(b => b.Id, b => b);
            Restart();
        }

        public void Restart()
        {
            if (_story == null) return;
            IsGameOver = false;
            GameOverMessage = "";
            _state = _story.Properties.ToDictionary(p => p.Key, p => p.Initial);
            NavigateTo(_story.StartBlock);
        }

        public Dictionary<string, double> GetState() => new(_state);

        public List<StateProperty> GetHudProperties()
        {
            if (_story == null) return new();
            return _story.Properties
                .Where(p => p.VisibleInHud)
                .OrderBy(p => p.HudOrder)
                .ToList();
        }

        public List<DecisionDefinition> GetAvailableDecisions()
        {
            if (CurrentBlock == null) return new();
            return CurrentBlock.Decisions
                .Where(d => d.Condition == null || EvaluateCondition(d.Condition))
                .ToList();
        }

        public void ApplyDecision(DecisionDefinition decision)
        {
            if (_story == null || IsGameOver) return;

            foreach (var effect in decision.Effects)
                ApplyEffect(effect);

            string? redirect = CheckPropertyRedirects();
            if (redirect != null)
            {
                NavigateTo(redirect);
                return;
            }

            NavigateTo(decision.TargetBlock);
        }

        private void NavigateTo(string blockId)
        {
            if (!_blockMap.TryGetValue(blockId, out var block))
            {
                IsGameOver = true;
                GameOverMessage = $"Eroare: blocul '{blockId}' nu a fost gasit.";
                return;
            }

            CurrentBlock = block;

            if (block.IsFinal)
            {
                IsGameOver = true;
                GameOverMessage = block.Text;
            }
        }

        private void ApplyEffect(EffectDefinition effect)
        {
            if (!_state.ContainsKey(effect.Property)) return;
            var prop = _story!.Properties.FirstOrDefault(p => p.Key == effect.Property);
            if (prop == null) return;

            double newVal = effect.Type.ToUpper() == "SET"
                ? effect.Value
                : _state[effect.Property] + effect.Value;

            _state[effect.Property] = Math.Max(prop.Min, Math.Min(prop.Max, newVal));
        }

        private string? CheckPropertyRedirects()
        {
            if (_story == null) return null;
            foreach (var prop in _story.Properties)
            {
                if (!_state.TryGetValue(prop.Key, out double val)) continue;
                if (val <= prop.Min && prop.OnMinBlock != null) return prop.OnMinBlock;
                if (val >= prop.Max && prop.OnMaxBlock != null) return prop.OnMaxBlock;
            }
            return null;
        }

        private bool EvaluateCondition(ConditionDefinition cond)
        {
            return cond.Type.ToUpper() switch
            {
                "COMPARISON" => EvaluateComparison(cond),
                "AND" => cond.Conditions?.All(EvaluateCondition) ?? true,
                "OR"  => cond.Conditions?.Any(EvaluateCondition) ?? false,
                _ => true
            };
        }

        private bool EvaluateComparison(ConditionDefinition cond)
        {
            if (cond.Property == null || !_state.TryGetValue(cond.Property, out double val))
                return false;

            return cond.Operator switch
            {
                "<"  => val <  cond.Value,
                "<=" => val <= cond.Value,
                ">"  => val >  cond.Value,
                ">=" => val >= cond.Value,
                "==" => Math.Abs(val - cond.Value) < 0.001,
                "!=" => Math.Abs(val - cond.Value) >= 0.001,
                _    => false
            };
        }
    }
}
