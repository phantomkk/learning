from typing import List


class Solution:
    def majorityElement(self, nums: List[int]) -> int:
        #[2,2,1,1,1,2,2]
        select_num = -1
        counter = 1
        for num in nums:
            if select_num != num:
                counter -= 1
            else:
                counter += 1
                
            if counter == 0:
                select_num = num 
                counter = 1
        
        print(f"Majourity Num: {select_num}")
        return select_num

if __name__ == "__main__":
    s = Solution()
    print(f'result: {s.majorityElement([1,1,1,2,2,3])}')
    print(f'result: {s.majorityElement([2,2,1,1,1,2,2])}')
    print(f'result: {s.majorityElement([2,2,3,3])}')
    print(f'result: {s.majorityElement([0,0,1,2,2,2,3,4])}')
    print(f'result: {s.majorityElement([2])}')
    print(f'result: {s.majorityElement([3,3])}')
    print(f'result: {s.majorityElement([1,3, 3])}')
    # print(f'result: {s.majorityElement([])}')