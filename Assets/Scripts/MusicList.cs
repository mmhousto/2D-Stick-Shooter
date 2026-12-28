using System;
using UnityEngine;

// Which music plays when, see AudioManager. The one in use is Assets/Resources/Music.asset.
[CreateAssetMenu(menuName = "ZombSquare/Music List")]
public class MusicList : ScriptableObject
{
    [Serializable]
    public class Piece
    {
        public AudioClip clip;
        [Tooltip("The files are not equally loud, and effects have to be heard over it")]
        [Range(0f, 1f)] public float volume = 0.5f;
    }

    public Piece menu;
    [Tooltip("Story levels")]
    public Piece calm;
    [Tooltip("Lockdowns, also those of Endless")]
    public Piece fight;
    public Piece boss;
    public Piece finalBoss;
    public Piece ending;
}
