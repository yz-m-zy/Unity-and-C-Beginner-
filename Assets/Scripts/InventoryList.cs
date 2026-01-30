using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//队列语法和模板
public class InventoryList<T> where T:class
{
    private T _item;
    public T item
    {
        get { return _item; }
    }
    
    public void SetItem(T newItem)
    {
        _item = newItem;
        Debug.Log("New item added...");
    }


    public InventoryList()
    {
        Debug.Log("Generic list initalized...");
    }
}