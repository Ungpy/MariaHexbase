using UnityEngine;
//************* ระวังค่า Enum เปลี่ยน ถ้าเกิดเราไป Assign ค่าผ่าน inspector *************
//************* ค่า Enum จะมีลำดับของมันอยู่แล้ว ถ้าเกิดเราเพิ่มตัวใหม่เข้าไปแทรกตำแหน่งของตัวที่มีอยู่จะทำให้เกิดการเคลื่อนได้ *************

//public enum EMenuBtn { None, Inventory, Party, ESC}
public enum EMainUI { None = 0, MainMenu = 1, Inventory = 2, Equipment = 3, Party = 4, ESC = 5 }
public enum EItemTag { item = 0, Helmet = 1, BodyArmour = 2, Weapon = 3, Boots = 4, Relic = 5, Equipment = 6, Armour = 7, Magic = 8, Physic = 9 }
public enum EEquipmentSlot {None = 0, Helmet = 10, BodyArmour = 20, Weapon = 30, Boots = 40, Relic = 50 };
public enum EDialogueSpriteAnim { None, SlideIn, SlideOut, Shake, Jump }

public enum ETestto { A1,B08,B1,B2,C1,D1 }

public enum ClassType { none = 0, attack = 100, defense = 101, support = 102, magic = 103 }

public enum EAttributeV2 { STR = 1, INT = 2, DEX = 3}

public enum ESkillTarget { none = 0, self = 1, ally = 2, enemy = 3, tile = 4}
public enum ETargetSearchType { FullCircle = 0, Ring = 1, Straight = 2}
public enum AttributeType { HP=0, MDamage=1, PDamage=2, Speed=3, Armour=4 }