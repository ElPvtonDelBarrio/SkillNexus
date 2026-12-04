
using UnityEngine;
using SkillNexus.DataStructures;

public class LinkedListTest : MonoBehaviour
{
    void Start()
    {
        CustomLinkedList<int> list = new CustomLinkedList<int>();

        list.Add(10);
        list.Add(20);
        list.Add(30);

        Debug.Log("Count: " + list.Count);

        list.Traverse(item => Debug.Log(item));

        Debug.Log("Contains 20: " + list.Find(20));

        list.Remove(20);

        Debug.Log("After removing 20:");

        list.Traverse(item => Debug.Log(item));
    }
}
