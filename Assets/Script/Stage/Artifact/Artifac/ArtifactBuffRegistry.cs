using System;
using System.Collections.Generic;

/// <summary>
/// 유물 id → 지속 버프 생성 표. 새 유물(버프형)을 추가할 때 여기에 한 줄을 추가한다.
/// 버프 클래스에서 유물 id를 찾을 때(GetId)도 이 표를 쓰므로 따로 고칠 곳이 없다.
/// 1회성 효과 유물은 ArtifactList.ArtifactOneFactory에 있다.
/// </summary>
public static class ArtifactBuffRegistry
{
    // 유물 버프는 스테이지 동안 사라지지 않는다.
    private const float PERMANENT = 999999f;

    private static readonly Dictionary<int, Func<Namo, BuffData, BufBase>> factories = new Dictionary<int, Func<Namo, BuffData, BufBase>>();
    private static readonly Dictionary<Type, int> idsByType = new Dictionary<Type, int>();

    static ArtifactBuffRegistry()
    {
        Register(501, (n, d) => new MiniSummonBowBuf(n, PERMANENT, d));
        Register(503, (n, d) => new MiniSummonDarkBuf(n, PERMANENT, d));
        Register(504, (n, d) => new PartyPowerBuf(n, PERMANENT));
        Register(508, (n, d) => new PerfectBuf(n, PERMANENT));
        Register(514, (n, d) => new PartyHpBuf(n, PERMANENT));
        Register(515, (n, d) => new GodSpearAttackBuf(n, PERMANENT));
        Register(516, (n, d) => new GrowHealthBuf(n, PERMANENT, d));
        Register(523, (n, d) => new AttackInjectMiniSwordBuf(n, PERMANENT));
        Register(524, (n, d) => new PartyFDamageBuf(n, PERMANENT));
        Register(518, (n, d) => new AttackMirrorBuf(n, PERMANENT));
        Register(519, (n, d) => new MiniSummonGhostBuf(n, PERMANENT, d));
        Register(520, (n, d) => new MiniSummonFighterBuf(n, PERMANENT, d));
        Register(521, (n, d) => new ExpertBuf(n, PERMANENT));
        Register(526, (n, d) => new WeakAuraBuf(n, PERMANENT));
        Register(528, (n, d) => new ShieldPowerUpBuf(n, PERMANENT, d));
        Register(529, (n, d) => new AuraSummonBuf(n, PERMANENT, d));
        Register(531, (n, d) => new AuraShieldUpgradeBuf(n, PERMANENT, d));
        Register(532, (n, d) => new MeleeAttackCrashBuf(n, PERMANENT));
        Register(533, (n, d) => new SummonExplodeBuf(n, PERMANENT));
        Register(534, (n, d) => new AuraGrowBuf(n, PERMANENT, d));
        Register(536, (n, d) => new ShieldSuperBuf(n, PERMANENT, d));
        Register(537, (n, d) => new PoisonBonusAttackBuf(n, PERMANENT));
        Register(538, (n, d) => new SummonUpgradeBuf(n, PERMANENT, d));
        Register(542, (n, d) => new WishHealBuf(n, PERMANENT));
        Register(544, (n, d) => new HolyGrailCurseBuf(n, PERMANENT));
        Register(543, (n, d) => new MyArtifactSuperBuf(n, PERMANENT, d));
        Register(547, (n, d) => new FountainPen(n, PERMANENT));
        Register(550, (n, d) => new ShieldInviBuf(n, PERMANENT, d));
        Register(551, (n, d) => new AttackExplodeBuf(n, PERMANENT));
        Register(552, (n, d) => new UpgradeAuraBuf(n, PERMANENT));
        Register(553, (n, d) => new SunPowerBuf(n, PERMANENT));
        Register(554, (n, d) => new MoonPowerBuf(n, PERMANENT));
        Register(555, (n, d) => new FirePowerBuf(n, PERMANENT));
        Register(556, (n, d) => new LastHolyGrailBuf(n, PERMANENT));
        Register(557, (n, d) => new GuardEngelBuf(n, PERMANENT, 50f));
        Register(558, (n, d) => new MeleeAttackCopyBuf(n, PERMANENT));
        Register(560, (n, d) => new ArtifactList.CrownRingBuf(n, PERMANENT, d));
        Register(561, (n, d) => new DevilTradeBuf(n, PERMANENT));
        Register(562, (n, d) => new DangerBuf(n, PERMANENT));
        Register(563, (n, d) => new SecWorldBuf(n, PERMANENT, d));
        Register(564, (n, d) => new DoubleShotBuf(n, PERMANENT));
        Register(565, (n, d) => new SpreadShotBuf(n, PERMANENT));
        Register(566, (n, d) => new CopyMeBuf(n, PERMANENT));
        Register(567, (n, d) => new SkillPowerUpBuf(n, PERMANENT));
        Register(568, (n, d) => new SizeUpBuf(n, PERMANENT));
        Register(569, (n, d) => new StunPowerBuf(n, PERMANENT));
        Register(570, (n, d) => new SlashAttackBuf(n, PERMANENT));
        Register(572, (n, d) => new ImpliedDocBuf(n, PERMANENT));
        Register(573, (n, d) => new AttackTowerBuf(n, PERMANENT));
        Register(574, (n, d) => new GrabExplodeBuf(n, PERMANENT));
        Register(575, (n, d) => new SuperHpUpBuf(n, PERMANENT, d));
        Register(577, (n, d) => new ThrepleShotBuf(n, PERMANENT));
        Register(578, (n, d) => new RealCopyBuf(n, PERMANENT));
        Register(579, (n, d) => new FreePowerBuf(n, PERMANENT));
        Register(580, (n, d) => new CrazyBuf(n, PERMANENT, 1f));
        Register(582, (n, d) => new DesertGuardBuf(n, PERMANENT));
        Register(583, (n, d) => new sabotenPreasureBuf(n, PERMANENT));
        Register(584, (n, d) => new DesertSpeedUpBuf(n, PERMANENT, 1f));
        Register(585, (n, d) => new PendantAttackBuf(n, PERMANENT));
        Register(586, (n, d) => new RitualSwordBuf(n, PERMANENT));
        Register(588, (n, d) => new TapeMeasureBuf(n, PERMANENT));
        Register(589, (n, d) => new PerfectSpringBuf(n, PERMANENT));
        Register(590, (n, d) => new VisionBookBuf(n, PERMANENT));
        Register(591, (n, d) => new DesertHeartBuf(n, PERMANENT));
        Register(592, (n, d) => new PyramidBuf(n, PERMANENT));
        Register(593, (n, d) => new AnubisBuf(n, PERMANENT));
        Register(595, (n, d) => new SunExplodeBuf(n, PERMANENT));
        Register(596, (n, d) => new IdolSignBuf(n, PERMANENT));
        Register(598, (n, d) => new DieAttackBuf(n, PERMANENT));
        Register(599, (n, d) => new SkillIceBlessBuf(n, PERMANENT));
        Register(600, (n, d) => new IceTornadoBuf(n, PERMANENT));
        Register(601, (n, d) => new iceOrbBuf(n, PERMANENT));
        Register(602, (n, d) => new IceGloveBuf(n, PERMANENT));
        Register(603, (n, d) => new SurvivalBuf(n, PERMANENT));
        Register(604, (n, d) => new IceGolamSummonBuf(n, PERMANENT));
        Register(605, (n, d) => new ShineSkillDamageBuf(n, PERMANENT));
        Register(606, (n, d) => new DistanceGuardBuf(n, PERMANENT));
        Register(607, (n, d) => new IceIcicleBuf(n, PERMANENT));
        Register(608, (n, d) => new IceFreezeBuf(n, PERMANENT));
        Register(609, (n, d) => new MeasurementBuf(n, PERMANENT));
        Register(610, (n, d) => new iceSwordBuf(n, PERMANENT));
        Register(611, (n, d) => new IceNinjaSummonBuf(n, PERMANENT));
        Register(617, (n, d) => new FireDamageAmpBuf(n, PERMANENT, d));
        Register(618, (n, d) => new FireMeltdownBuf(n, PERMANENT));
        Register(619, (n, d) => new FireOrbBuf(n, PERMANENT));
        Register(621, (n, d) => new FireStormBuf(n, PERMANENT));
    }

    private static void Register<T>(int id, Func<Namo, BuffData, T> create) where T : BufBase
    {
        factories.Add(id, (namo, buffData) => create(namo, buffData));
        idsByType.Add(typeof(T), id);
    }

    /// <summary>등록된 유물이면 버프를 만들고, 아니면 null.</summary>
    public static BufBase Create(Namo namo, int id, BuffData buffData)
    {
        return factories.TryGetValue(id, out var create) ? create(namo, buffData) : null;
    }

    /// <summary>버프 클래스의 유물 id. 등록되지 않은 클래스면 -1.</summary>
    public static int GetId(Type buffType)
    {
        return idsByType.TryGetValue(buffType, out int id) ? id : -1;
    }

    public static bool IsRegistered(int id) => factories.ContainsKey(id);
}
