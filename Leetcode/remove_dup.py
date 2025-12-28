import timeit
from typing import List


class Solution: 
    
    def removeElement_2(self, nums: List[int]) -> int:
        k = 0
        s = set()
        for num in nums:
            if num not in s :
                nums[k] = num
                k+=1
                s.add(num)
                print(num, end=" ")
        
        return k    
    
    def removeElement_3(self, nums: List[int]) -> int:
        k = 0
        for index in range(0, len(nums)):
            if index -1 < 0:
                nums[k] = nums[index]
                k+=1
                continue
                
            if nums[index-1] != nums[index]: 
                nums[k]=nums[index]
                k+=1
                
        for i in range(0, k):
            print(nums[i], end=" ")
        return k    
    
    def removeDuplicates(self, nums: List[int]) -> int:
        if not nums:
            return 0
        
        k = 1
        for index in range(1, len(nums)):                
            # if nums[index-1] != nums[index]: #speed 3ms        
            if nums[index] != nums[index-1]:   #speed 0ms
                nums[k]=nums[index]
                k+=1
                
        # for i in range(0, k):
        #     print(nums[i], end=" ")
        return k
    def removeDuplicates2(self, nums: List[int]) -> int:
        if not nums:
            return 0
        
        k = 1
        for index in range(1, len(nums)):                
            # if nums[index-1] != nums[index]: #speed 3ms        
            if nums[index-1] != nums[index]:   #speed 0ms
                nums[k]=nums[index]
                k+=1
                
        # for i in range(0, k):
        #     print(nums[i], end=" ")
        return k
    
    def test_performance(self):
        nums = list(range(10000)) + list(range(10000))
        
        # Test cách 1
        time1 = timeit.timeit(
            lambda: self.removeDuplicates(nums.copy()),
            number=1000
        )
        
        # Test cách 2
        time2 = timeit.timeit(
            lambda: self.removeDuplicates2(nums.copy()),
            number=1000
        )
        
        print(f"Cách 1: {time1:.3f}s")
        print(f"Cách 2: {time2:.3f}s")          
if __name__ == "__main__":
    s = Solution()
    s.test_performance()
    print(f'result: {s.removeElement_1([1,2])}')
    print(f'result: {s.removeElement_1([2,2,3,3])}')
    print(f'result: {s.removeElement_1([0,0,1,2,2,2,3,4])}')
    print(f'result: {s.removeElement_1([2])}')
    print(f'result: {s.removeElement_1([3,3])}')
    print(f'result: {s.removeElement_1([1,3, 3])}')
    print(f'result: {s.removeElement_1([])}')