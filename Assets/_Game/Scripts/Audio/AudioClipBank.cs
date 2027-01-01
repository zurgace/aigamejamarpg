using UnityEngine;

namespace Game.Audio
{
    /// <summary>
    /// Clip references for the prototype hooks. The WAV files stay in Assets/_Game/Audio.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Audio Clip Bank", fileName = "AudioClipBank")]
    public class AudioClipBank : ScriptableObject
    {
        public AudioClip[] normalParry;
        public AudioClip[] perfectParry;
        public AudioClip[] guardBlock;
        public AudioClip[] playerDamage;
        public AudioClip deathblowStandard;
        public AudioClip deathblowFinal;
        public AudioClip bossShutdown;
        public AudioClip phaseTransitionStinger;
        public AudioClip[] telegraphWhite;
        public AudioClip telegraphWhiteLong;
        public AudioClip[] telegraphRed;
        public AudioClip respawn;
        public AudioClip checkpoint;
        public AudioClip[] playerGuard;
        public AudioClip[] enemyBlock;
        public AudioClip[] enemyArmoredHit;
        public AudioClip[] katanaHit;
        public AudioClip[] robotEnemyHit;
        public AudioClip[] lowSweepScrape;
        public AudioClip playerPostureBreak;
        public AudioClip[] glaiveSwing;
        public AudioClip[] strikerSwing;
        public AudioClip strikerSwingDelayed;
        public AudioClip[] strikerHit;
        public AudioClip strikerHitDelayed;
        public AudioClip lancerCloakIn;
        public AudioClip lancerCloakOut;
        public AudioClip lancerCloakBreak;
        public AudioClip lancerCloakLoop;
        public AudioClip gunnerChargeAimed;
        public AudioClip gunnerChargeTwin1;
        public AudioClip gunnerChargeTwin2;
        public AudioClip[] gunnerShot;
        public AudioClip[] selectHover;
        public AudioClip selectConfirm;
        public AudioClip pauseIn;
        public AudioClip pauseOut;
        public AudioClip captureDroneHoverLoop;
        public AudioClip captureDroneTractor;
        public AudioClip captureImpact;
        public AudioClip captureDroneFlyoff;
        public AudioClip printerUiOpen;
        public AudioClip printerUiClose;
        public AudioClip printerPurchase;
        public AudioClip printerPrint;
        public AudioClip printerComplete;
        public AudioClip uiError;
        public AudioClip endingCeramicCrack;
        public AudioClip endingRedShift;
        public AudioClip[] infiltratorWalk;
        public AudioClip[] infiltratorRun;
        public AudioClip[] astraBoltLaunch;
        public AudioClip astraLanceTell;
        public AudioClip astraLanceLaunch;
        public AudioClip astraPullSuction;
        public AudioClip astraPullRelease;
        public AudioClip titanCoreAbsorb;
        public AudioClip titanGrowthP2;
        public AudioClip titanGrowthP3;
        public AudioClip titanGrowthSettle;
        public AudioClip titanSweepTell;
        public AudioClip titanStompTell;
        public AudioClip titanPalmSweep;
        public AudioClip titanStomp;
        public AudioClip titanFlickLaunch;
        public AudioClip titanShockwaveTravelLoop;
        public AudioClip titanShockwaveImpact;
        public AudioClip titanPunchWindup;
        public AudioClip titanPunchSlowMo;
        public AudioClip titanSpectacleParry;
        public AudioClip titanPunchHit;
        public AudioClip energyRingWarning;
        public AudioClip energyRingSpawn;
        public AudioClip energyRingActiveLoop;
        public AudioClip[] energyRingPassBy;
        public AudioClip[] irisRingThrow;
        public AudioClip irisRingWhirLoop;
        public AudioClip irisRingReturnFlutter;
        public AudioClip[] irisRingCatch;
        public AudioClip irisRingTrapArm;
        public AudioClip irisRingTrapTrigger;
        public AudioClip irisThrusterDive;
        public AudioClip irisThrusterDiveLand;
        public AudioClip irisWallKick;
        public AudioClip[] irisCartwheelSwing;
        public AudioClip[] irisCartwheelHit;
        public AudioClip irisKnockdown;
        public AudioClip[] wallRunStep;
        public AudioClip cliffDiveWhoosh;
        public AudioClip selfCatch;
        public AudioClip selfCatchLanding;
        public AudioClip[] kaedeDraw;
        public AudioClip[] kaedeSheathClick;
        public AudioClip kaedeSheathDoubleClick;
        public AudioClip kaedeTeleportOut;
        public AudioClip kaedeTeleportIn;
        public AudioClip kaedeDelayedSlash;
    }
}
