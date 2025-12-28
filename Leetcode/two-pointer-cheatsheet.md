# 📘 Two Pointer Technique — Tổng hợp Toàn Bộ Kiến Thức

---

## 1. Tổng quan

**Two Pointer** là kỹ thuật dùng **hai con trỏ (index)** để duyệt một cấu trúc tuyến tính như **array** hoặc **string**.  
Mục tiêu:
- Giảm độ phức tạp từ `O(n^2)` xuống `O(n)`
- Duyệt hiệu quả các đoạn liên tục hoặc cặp phần tử có tính thứ tự

Hai dạng chính:

| Dạng | Hướng di chuyển | Ứng dụng điển hình |
|------|------------------|--------------------|
| **Opposite Direction** | Một trỏ từ đầu, một từ cuối, tiến về giữa | Tìm cặp tổng, palindrome, container problems |
| **Same Direction (Sliding Window)** | Hai trỏ cùng chiều, điều chỉnh độ dài cửa sổ | Subarray / substring problems |

---

## 2. Dạng 1 — Opposite Direction

### 🔹 Mô tả
- Hai con trỏ `left` và `right` bắt đầu từ hai đầu mảng  
- Di chuyển về giữa tùy theo điều kiện  

### 📌 Các bài toán tiêu biểu
| Bài toán | Mô tả ngắn | Ghi chú |
|-----------|-------------|---------|
| **2Sum (Sorted)** | Tìm hai phần tử có tổng = target | Giảm từ `O(n^2)` → `O(n)` |
| **3Sum / 4Sum** | Fix 1 phần tử, tìm cặp còn lại bằng 2 pointer | Sau khi sort |
| **Palindrome Check** | So sánh từng cặp ký tự hai đầu | Áp dụng cho string hoặc linked list |
| **Reverse Array / String** | Đảo ngược in-place | Swap `left` và `right` |
| **Move Zeros / Partition** | Tách phần tử theo điều kiện | Có thể kết hợp quick partition |
| **Container With Most Water** | Tối đa hóa diện tích | Hai trỏ đầu–cuối, move trỏ có height nhỏ hơn |
| **Trapping Rain Water** | Tính lượng nước chứa được | Kết hợp với prefix max/min |

### 🧩 Pseudocode Mẫu
```python
def two_sum_sorted(arr, target):
    left, right = 0, len(arr) - 1
    while left < right:
        s = arr[left] + arr[right]
        if s == target:
            return (arr[left], arr[right])
        elif s < target:
            left += 1
        else:
            right -= 1
    return None
```

---

## 3. Dạng 2 — Same Direction (Sliding Window)

### 🔹 Mô tả
- Hai con trỏ `left` và `right` cùng chạy từ đầu → cuối  
- Dùng để mở rộng / thu hẹp một **window** chứa các phần tử hợp lệ

### 📌 Các bài toán tiêu biểu
| Bài toán | Mô tả | Cấu trúc hỗ trợ |
|-----------|--------|----------------|
| **Longest Substring Without Repeating Characters** | Cửa sổ chứa ký tự duy nhất | `set()` |
| **Subarray Sum ≤ K** | Duy trì tổng ≤ k | Prefix sum / sliding window |
| **Minimum Size Subarray Sum ≥ K** | Tìm cửa sổ nhỏ nhất thỏa điều kiện | Cộng dồn và di chuyển left |
| **Max Consecutive Ones** | Duy trì số 0 trong cửa sổ ≤ k | Đếm |
| **Anagrams / Permutation in String** | Kiểm tra substring chứa cùng ký tự | `dict` hoặc `Counter` |

### 🧩 Pseudocode Mẫu
```python
def longest_substring(s):
    seen = set()
    left = 0
    max_len = 0
    for right in range(len(s)):
        while s[right] in seen:
            seen.remove(s[left])
            left += 1
        seen.add(s[right])
        max_len = max(max_len, right - left + 1)
    return max_len
```

---

## 4. Dạng 3 — Xử lý 2 Mảng Đã Sắp Xếp

### 📌 Các bài toán tiêu biểu
| Bài toán | Ý tưởng | Độ phức tạp |
|-----------|----------|-------------|
| **Merge 2 Sorted Arrays** | Di chuyển cả 2 con trỏ | `O(n + m)` |
| **Intersection of 2 Arrays** | So sánh phần tử tại hai trỏ | `O(n + m)` |
| **Union of 2 Arrays** | Giống merge, nhưng loại trùng | `O(n + m)` |

### 🧩 Pseudocode
```python
def merge_sorted(a, b):
    i = j = 0
    merged = []
    while i < len(a) and j < len(b):
        if a[i] <= b[j]:
            merged.append(a[i])
            i += 1
        else:
            merged.append(b[j])
            j += 1
    return merged + a[i:] + b[j:]
```

---

## 5. Dạng 4 — Partition / Reordering Problems

| Bài toán | Mô tả |
|-----------|--------|
| **Dutch National Flag Problem** | Phân loại 0,1,2 | Dùng 3 pointer |
| **Move Negative Numbers to Left** | Hoán đổi tại chỗ, giữ nguyên thứ tự |
| **Reorder Even–Odd Elements** | Giữ even một phía, odd phía còn lại |

### 🧩 Pseudocode
```python
def dutch_flag(nums):
    low, mid, high = 0, 0, len(nums) - 1
    while mid <= high:
        if nums[mid] == 0:
            nums[low], nums[mid] = nums[mid], nums[low]
            low += 1; mid += 1
        elif nums[mid] == 1:
            mid += 1
        else:
            nums[mid], nums[high] = nums[high], nums[mid]
            high -= 1
```

---

## 6. Độ phức tạp Tổng hợp

| Dạng | Thời gian | Bộ nhớ | Ghi chú |
|------|------------|--------|---------|
| Opposite Direction | `O(n)` | `O(1)` | Tìm cặp / đảo ngược |
| Sliding Window | `O(n)` | `O(1)`–`O(k)` | Tùy dùng hash/set |
| Merge / Intersection | `O(n + m)` | `O(1)` | Cần mảng sorted |
| Partition | `O(n)` | `O(1)` | In-place |

---

## 7. Checklist Nhận Dạng Bài Two Pointer

✅ Dữ liệu **tuyến tính** (array / string / linked list)  
✅ Cần **tối ưu** từ `O(n^2)` → `O(n)`  
✅ Có thể mô tả bằng **cửa sổ hoặc cặp di chuyển dần**  
✅ Dữ liệu có thể **sorted** hoặc **liên tục**

---

## 8. Mindmap Tổng Kết

```
Two Pointer
├── Opposite Direction
│   ├── 2Sum / 3Sum
│   ├── Palindrome
│   ├── Reverse / Move Zero
│   ├── Container / Rain Water
│
├── Same Direction (Sliding Window)
│   ├── Longest Substring
│   ├── Subarray Sum
│   ├── Anagrams
│
├── Sorted Arrays
│   ├── Merge
│   ├── Intersection
│
└── Partition
    ├── Dutch Flag
    ├── Even–Odd
```
---

> ✳️ **"Hai con trỏ – Một hướng tư duy"**  
> Nếu bài toán có thể giảm từ so sánh toàn cục sang so sánh cục bộ (cặp hoặc đoạn),  
> thì **90% khả năng Two Pointer áp dụng được.**
