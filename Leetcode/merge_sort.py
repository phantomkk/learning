from typing import List


class Solution1:
    def merge(self, nums1: List[int], m: int, nums2: List[int], n: int) -> None:
        """
        Do not return anything, modify nums1 in-place instead.
        """ 

        i, k = 0, 0
        length = m + n
        while i < length and k < n:
            if nums1[i] == 0:
                while i<length and k < n:
                    nums1[i] = nums2[k]
                    i+=1
                    k+=1
                return
                    
            if nums1[i] <= nums2[k]:
                i+=1
            else:
                k = n - 1
                while k >= 0:
                    if nums1[i] > nums2[k]:
                        self.swap(nums1, nums2, i, k)
                    k-=1
                i+=1
                k = 0
        
        print(nums1)
        
class Solution2:
    def merge(self, nums1: List[int], m: int, nums2: List[int], n: int) -> None:
        """
        Do not return anything, modify nums1 in-place instead.
        """ 

        i = m -1
        j = n - 1
        k = m + n - 1
        while i >=0 and j >= 0:
            if nums1[i] > nums2[j]:
                nums1[k] = nums1[i]
                i-=1
            else:
                nums1[k] = nums2[j]
                j-=1
            k-=1
            
        while j >= 0:
            nums1[k] = nums2[j]
            k -= 1
            j-=1

            
        print(nums1)
        


    def swap(self, nums1: List[int], nums2: List[int], i: int, j: int) -> None:
        """
        Swap elements at indices i and j in the list nums.
        """
        nums1[i], nums2[j] = nums2[j], nums1[i]

if __name__ == "__main__":
    print("Merge Sorted Array")
    sol = Solution2()
    # Example 1
    # nums1 = [1, 2, 3, 0, 0, 0]
    # m = 3
    # nums2 = [2, 5, 6]
    # n = 3
    # sol.merge(nums1, m, nums2, n)
    # print("Merged nums1:", nums1)

    # Example 2
    # nums1 = [0]
    # m = 0
    # nums2 = [1]
    # n = 1
    
    # Example 1
    nums1 = [4, 5, 6, 0, 0] # k = 4
    m = 3
    nums2 = [1,2]
    n = 2
    sol.merge(nums1, m, nums2, n)
    print("Merged nums1:", nums1)  
    print("Merged nums2:", nums2)  