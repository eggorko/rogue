using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NPCDatabase", menuName = "Rogue/NPCDatabase")]
public class NPCDatabase : ScriptableObject {
    public List<NPC> npcs = new List<NPC>();

}