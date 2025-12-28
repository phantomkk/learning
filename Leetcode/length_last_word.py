from typing import List


class Solution:
    def lengthOfLastWord(self, s: str) -> int:
        if not s:
            return 0
        counter = 0
        for idx in range(len(s) - 1, -1, -1):
            if s[idx] == ' ' and counter == 0:
                continue
            
            if s[idx] == ' ' and counter != 0:
                return counter
            
            counter += 1
        
        return counter
          

if __name__ == "__main__":
    s = Solution() 
    print(s.lengthOfLastWord('Hellow orld'))
    print(s.lengthOfLastWord('Hello'))
    print(s.lengthOfLastWord(' '))
    print(s.lengthOfLastWord(''))
    print(s.lengthOfLastWord('He he he '))