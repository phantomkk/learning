from typing import List

roman_chars = {"I": 1,
               "IV": 4,
               "V": 5,
               "IX": 9,
               "X": 10,
               "XL": 40,
               "L": 50,
               "XC": 90,
               "C": 100,
               "D": 500,
               "M": 1000,
               "CD": 400,
               "CM": 900,
               }
class Solution:
    def romanToInt1(self, s: str) -> int:
        counter = len(s) - 1
        sum = 0
        while(counter >= 0):
            chr = s[counter]
            if chr == 'V':
                if counter > 0 and s[counter-1] == 'I':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
                    
            if chr == 'X':
                if counter > 0 and s[counter-1] == 'I':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
                    
            if chr == 'L':
                if counter > 0 and s[counter-1] == 'X':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
                    
            if chr == 'C':
                if counter > 0 and s[counter-1] == 'X':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
                    
            if chr == 'D':
                if counter > 0 and s[counter-1] == 'C':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
                    
            if chr == 'M':
                if counter > 0 and s[counter-1] == 'C':
                    sum += roman_chars[f"{s[counter-1]}{chr}"]
                    counter-=2
                else:
                    sum += roman_chars[f"{chr}"]
                    counter-=1
                continue
            
            sum += roman_chars[f"{chr}"]
            counter-=1 
        return sum
        
    def romanToInt(self, s: str) -> int:
        values = {"I":1,"V":5,"X":10,"L":50,"C":100,"D":500,"M":1000}
        total = 0
        for i in range(len(s)-1):
            if values[s[i]] < values[s[i+1]]:
                total -= values[s[i]]
            else:
                total += values[s[i]]
        
        total += values[s[i+1]]
        return total 
        
            
if __name__ == "__main__":
    s = Solution()
    # print(s.romanToInt("MCMXCIV"))
    # print(s.romanToInt("III"))
    print(s.romanToInt("LVIII"))
    print(s.romanToInt("MCMXCIV"))
    print(s.romanToInt("MCMXCIV"))