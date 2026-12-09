public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
        return false;

        Dictionary<char, int> frequency = new();
        foreach(var ss in s){
            if(frequency.ContainsKey(ss))
            {
              frequency[ss]++; 
            }
            else{
               frequency[ss] = 1;;  
            }
        }

            foreach(var tt in t){
            if(!frequency.ContainsKey(tt) || frequency[tt] == 0 ){
              return false;
            }
            else{
               frequency[tt]--;  
            }
        }

        return true;
    }
}
