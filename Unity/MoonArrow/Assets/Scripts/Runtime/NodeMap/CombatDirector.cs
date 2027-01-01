using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Narrative;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 即時戰鬥節奏：敵人蓄力出手、攻擊回饋、Break、HP 歸零後慢動作消散。
    /// </summary>
    public sealed class CombatDirector : MonoBehaviour
    {
        private NodeMapPrototypeBootstrap _boot;
        private int _seenAction;
        private int _seenStrike;
        private CombatPhase _seenPhase = CombatPhase.Fighting;
        private bool _defeatStarted;
        private float _defeatAge;
        private bool _leftCombat;

        public bool DefeatPlaying => _defeatStarted && !_leftCombat;
        public float DefeatAge => _defeatAge;

        public void Bind(NodeMapPrototypeBootstrap boot)
        {
            _boot = boot;
        }

        private void Update()
        {
            if (_boot == null || _boot.Session == null) return;
            var session = _boot.Session;
            var stage = GetComponent<CombatPlaceholderStage>();
            if (session.Screen != PrototypeScreen.Combat || session.Combat == null)
            {
                ResetWatch();
                if (Time.timeScale != 1f) Time.timeScale = 1f;
                return;
            }

            var fight = session.Combat;
            if (!_defeatStarted)
            {
                session.CombatTick(Time.deltaTime);
            }

            if (stage != null)
            {
                stage.SetEnemyWindup(fight.EnemyWindingUp && !_defeatStarted);
            }

            if (fight.ActionSerial != _seenAction)
            {
                _seenAction = fight.ActionSerial;
                if (stage != null)
                {
                    if (fight.LastCardIndex >= 0) stage.PlayCardCast();
                    else stage.PlayBasicAttack();
                    if (fight.LastOrbsGained > 0) stage.PlayOrbFlight(fight.LastOrbsGained);
                }
            }

            if (fight.EnemyStrikeSerial != _seenStrike)
            {
                _seenStrike = fight.EnemyStrikeSerial;
                stage?.PlayEnemyStrike();
            }

            if (fight.Phase == CombatPhase.Break && _seenPhase != CombatPhase.Break)
            {
                stage?.PlayBreak();
            }

            _seenPhase = fight.Phase;

            if (fight.Phase == CombatPhase.Victory && fight.EnemyHp <= 0 && !_defeatStarted)
            {
                _defeatStarted = true;
                _defeatAge = 0f;
                Time.timeScale = 0.28f;
                stage?.BeginDissolve();
            }

            if (_defeatStarted && !_leftCombat)
            {
                _defeatAge += Time.unscaledDeltaTime;
                if (_defeatAge >= 1.35f && (stage == null || stage.DissolveFinished || _defeatAge >= 2.1f))
                {
                    Time.timeScale = 1f;
                    session.LeaveCombat();
                    _leftCombat = true;
                    stage?.ResetPresentation();
                }
            }
        }

        private void ResetWatch()
        {
            _seenAction = 0;
            _seenStrike = 0;
            _seenPhase = CombatPhase.Fighting;
            _defeatStarted = false;
            _defeatAge = 0f;
            _leftCombat = false;
        }
    }
}
