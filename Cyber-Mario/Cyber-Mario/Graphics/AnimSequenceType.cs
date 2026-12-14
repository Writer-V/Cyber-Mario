namespace CyberMario.Graphics;
public enum AnimSequenceType
{
    Default, //For when nothing applies

    //Characters
    IdleLeft, IdleRight, IdleUp, IdleDown,
    IdleUpLeft, IdleUpRight, IdleDownLeft, IdleDownRight,
    MoveLeft, MoveRight, MoveUp, MoveDown,
    MoveUpLeft, MoveUpRight, MoveDownLeft, MoveDownRight,
    JumpLeft, JumpRight, JumpUp, JumpDown,
    JumpUpLeft, JumpUpRight, JumpDownLeft, JumpDownRight,
    MeleeDown, MeleeLeft, MeleeRight, MeleeUp,
    MeleeUpLeft, MeleeUpRight, MeleeDownLeft, MeleeDownRight,
    RangedLeft, RangedRight, RangedUp, RangedDown,
    RangedUpLeft, RangedUpRight, RangedDownLeft, RangedDownRight,
    DefendLeft, DefendRight, DefendUp, DefendDown,
    DefendUpLeft, DefendUpRight, DefendDownLeft, DefendDownRight,
    PoseLeft, PoseRight, PoseUp,PoseDown,
    PoseUpLeft, PoseUpRight, PoseDownLeft, PoseDownRight,
    HitLeft, HitRight, HitUp, HitDown,
    HitUpLeft, HitUpRight, HitDownLeft, HitDownRight,
    DeathLeft, DeathRight, DeathUp, DeathDown,
    DeathUpLeft, DeathUpRight, DeathDownLeft, DeathDownRight,

    // Other
    Explosion, DustImpact, //Effects
    Creation //On creation, before regular animations
}