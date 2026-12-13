using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "FootfallSO", menuName = "Data/FootFall")]
public class FootFallSO : ScriptableObject
{
    [SerializeField] List<AreaFootFall> footfalls = new List<AreaFootFall>();

    public int GetTotalPeople()
    {
        int res = 0;
        foreach (var footfall in footfalls) res += footfall.employees + footfall.workers;
        return res;
    }

    public int GetTotalEmployees()
    {
        int res = 0;
        foreach(var footfall in footfalls) res += footfall.employees;
        return res;
    } 
    public int GetTotalWorkers()
    {
        int res = 0;
        foreach( var footfall in footfalls ) res += footfall.workers;
        return res;
    }

    public int GetPeopleAt(Area area)
    {
        AreaFootFall footfall = footfalls.Find(x => x.area == area);
        if (footfall.Equals(default)) return 0;
        return footfall.employees + footfall.workers;
    }

    public int GetEmployeesAt(Area area)
    {
        AreaFootFall footfall = footfalls.Find(x => x.area == area);
        if (footfall.Equals(default)) return 0;
        return footfall.employees;
    }

    public int GetWorkersAt(Area area)
    {
        AreaFootFall footfall = footfalls.Find(x => x.area == area);
        if (footfall.Equals(default)) return 0;
        return footfall.workers;
    }
}
