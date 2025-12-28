from typing import List


class Solution:
    def removeElement_2(self, nums: List[int], val: int) -> int:
        for index,value in enumerate(nums):
            print(str(value) + ' ', end="")
        i = 0
        j = len(nums) - 1
        if len(nums) == 1 and nums[i] != val:
            return 1
        if len (nums) == 2 and nums[i] == nums[j] == val:
            return 0
        if len (nums) == 2 and nums[i] != val and nums[j] != val:
            return 2
        
        while i < j:
            if nums[i] == val and nums[j] != val:
                nums[i] = nums[j]
                nums[j] = -1
                i += 1
                j -= 1
            while i < len(nums) and nums[i] != val and i <= j :
                i += 1
            while j > 0 and nums[j] == val and i <= j  :
                nums[j] = - 1
                j -= 1
        return i
    
    def removeElement_1(self, nums: List[int], val: int) -> int:
        k = 0
        for num in nums:
            if num != val:
                nums[k] = num
                k+=1
        return k
                
if __name__ == "__main__":
    s = Solution()
    print(f'result: {s.removeElement_2([1,2], 3)}')
    print(f'result: {s.removeElement_2([3,2,2,3], 3)}')
    print(f'result: {s.removeElement_2([0,1,2,2,3,0,4,2], 2)}')
    print(f'result: {s.removeElement_2([2], 3)}')
    print(f'result: {s.removeElement_2([3,3], 3)}')
    print(f'result: {s.removeElement_2([3,1, 3], 3)}')
    print(f'result: {s.removeElement_2([], 3)}')