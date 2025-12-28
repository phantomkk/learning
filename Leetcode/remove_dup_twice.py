import timeit
from typing import List


class Solution: 
     
    
    def removeElement_2(self, nums: List[int]) -> int:
        if not nums:
            return 0
        
        l = len(nums)
        if l <= 2:
            return l
           
        k = 2
        previous_two = nums[0]
        for index in range(2, l):                    
            if nums[index] != previous_two:   #speed 0ms
                previous_two = nums[index-1]  
                nums[k]=nums[index]
                k+=1
            else:
                previous_two = nums[index-1]    
        for i in range(0, k):
            print(nums[i], end=" ")
        return k    
    
    def removeElement_1(self, nums: List[int]) -> int:
        if not nums:
            return 0
        
        k=0
        for num in nums:                    
            if k < 2 or num != nums[k-2]:
                nums[k] = num
                k+=1
            
        for i in range(0, k):
            print(nums[i], end=" ")
        return k 
            
if __name__ == "__main__":
    s = Solution()
    print(f'result: {s.removeElement_1([1,1,1,2,2,3])}')
    print(f'result: {s.removeElement_1([1,2])}')
    print(f'result: {s.removeElement_1([2,2,3,3])}')
    print(f'result: {s.removeElement_1([0,0,1,2,2,2,3,4])}')
    print(f'result: {s.removeElement_1([2])}')
    print(f'result: {s.removeElement_1([3,3])}')
    print(f'result: {s.removeElement_1([1,3, 3])}')
    print(f'result: {s.removeElement_1([])}')