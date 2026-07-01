# AWS S3 Setup Guide

Hướng dẫn cấu hình AWS S3 để upload ảnh từ ứng dụng Node.js.

## 1. Tạo S3 Bucket

### Bước 1: Truy cập S3

* Đăng nhập AWS Console.
* Tìm kiếm **S3**.
* Chọn **Create bucket**.

### Bước 2: Cấu hình Bucket

Ví dụ:

```text
Bucket name: hotelmini-images
Region: Asia Pacific (Singapore) ap-southeast-1
```

### Bước 3: Object Ownership

Chọn:

```text
ACLs disabled (recommended)
Bucket owner enforced
```

### Bước 4: Block Public Access

Nếu sử dụng Presigned URL:

```text
✓ Block all public access
```

Giữ nguyên mặc định.

### Bước 5: Create Bucket

Nhấn:

```text
Create bucket
```

---

## 2. Tạo IAM User

### Bước 1: Truy cập IAM

AWS Console → IAM → Users

Chọn:

```text
Create User
```

### Bước 2: Đặt tên User

Ví dụ:

```text
hotelmini-s3-user
```

Nhấn:

```text
Next
```

---

## 3. Cấp quyền cho IAM User

Tại bước:

```text
Permissions options
```

Chọn:

```text
Attach policies directly
```

Tìm kiếm:

```text
AmazonS3FullAccess
```

Đánh dấu chọn policy này.

Nhấn:

```text
Next
```

Sau đó:

```text
Create User
```

---

## 4. Tạo Access Key

Sau khi tạo User:

```text
IAM
→ Users
→ hotelmini-s3-user
→ Security credentials
```

Tìm mục:

```text
Access Keys
```

Chọn:

```text
Create access key
```

### Use Case

Chọn:

```text
Application running outside AWS
```

Nhấn:

```text
Next
```

Tích xác nhận.

Nhấn:

```text
Create Access Key
```

AWS sẽ cung cấp:

```text
Access Key ID
Secret Access Key
```

Lưu lại ngay vì Secret Key chỉ hiển thị một lần.

---

## 5. Lấy Region

Mở bucket vừa tạo.

Ví dụ:

```text
hotelmini-images
```

Region thường là:

```text
ap-southeast-1
```

hoặc

```text
ap-southeast-2
```

---

## 6. Cấu hình Environment Variables

Tạo file:

```text
.env
```

Ví dụ:

```env
AWS_ACCESS_KEY=AKIAXXXXXXXXXXXXXXXX

AWS_SECRET_KEY=xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

AWS_REGION=ap-southeast-1

AWS_BUCKET_NAME=hotelmini-images
```

---

## 7. Cài AWS SDK

### AWS SDK v3

```bash
npm install @aws-sdk/client-s3
npm install @aws-sdk/s3-request-presigner
```

---

## 8. Kiểm tra kết nối S3

Ví dụ:

```javascript
import { S3Client } from "@aws-sdk/client-s3";

const s3 = new S3Client({
    region: process.env.AWS_REGION,
    credentials: {
        accessKeyId: process.env.AWS_ACCESS_KEY,
        secretAccessKey: process.env.AWS_SECRET_KEY,
    },
});

console.log("S3 Connected");
```

---

## 9. Các lỗi thường gặp

### InvalidAccessKeyId

Nguyên nhân:

* Access Key ID sai.
* Access Key đã bị xóa.
* Chưa tạo Access Key.
* Đọc sai biến môi trường.

Kiểm tra:

```text
IAM
→ Users
→ Security Credentials
→ Access Keys
```

Đảm bảo:

```text
Status = Active
```

---

### AccessDenied

Nguyên nhân:

* User không có quyền S3.
* Bucket Policy chặn truy cập.

Kiểm tra:

```text
AmazonS3FullAccess
```

đã được gán cho User hay chưa.

---

### NoSuchBucket

Nguyên nhân:

```env
AWS_BUCKET_NAME=sai_ten_bucket
```

Kiểm tra lại tên bucket trên AWS S3.

---

## 10. Thông tin cấu hình ví dụ

```env
AWS_ACCESS_KEY=AKIAxxxxxxxxxxxxxxxx

AWS_SECRET_KEY=xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

AWS_REGION=ap-southeast-1

AWS_BUCKET_NAME=hotelmini-images
```
