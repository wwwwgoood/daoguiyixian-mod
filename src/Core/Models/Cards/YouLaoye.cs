using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace MegaCrit.Sts2.Core.Models.Cards;

public sealed class YouLaoye : CardModel
{
    // 定义动态变量：MaxHp 2点，Damage 17点
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new MaxHpVar(2m),
        new DamageVar(17m, ValueProp.Move)
    };

    public YouLaoye()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) // 1费，攻击牌，白色(普通)稀有度，目标为任意敌人
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 失去最大生命值，参考 BrightestFlame 的写法
        await CreatureCmd.LoseMaxHp(choiceContext, base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue, isFromCard: true);
		
        // 2. 造成伤害，参考 Hemokinesis 的 Attack 方法
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    // 3. 核心逻辑：打出后返回手牌，参考 ParticleWall 的写法
    protected override PileType GetResultPileType()
    {
        PileType resultPileType = base.GetResultPileType();
        if (resultPileType != PileType.Discard)
        {
            return resultPileType;
        }
        return PileType.Hand; // 返回手牌
    }

    protected override void OnUpgrade()
    {
        // 升级效果：增加3点伤害
        base.DynamicVars.Damage.UpgradeValueBy(3m);
    }
}