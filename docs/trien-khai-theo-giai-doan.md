# Roadmap Triển Khai Dự Án

File này tóm tắt luồng triển khai theo giai đoạn cho phần mềm mô phỏng học lập trình C++ bằng flowchart trên Unity. Roadmap bám theo spec hiện có, ưu tiên xây dựng MVP gọn trước rồi mở rộng từng module độc lập.

## Sơ đồ roadmap tổng quan

```mermaid
flowchart LR
    P0([Khởi động dự án]) --> P1

    subgraph P1["Giai đoạn 1: MVP nền tảng"]
        P1A["Khung UI 2 vùng\nSidebar + content area"]
        P1B["Dữ liệu bài học\nScriptableObject"]
        P1C["Flowchart playback\nRun / Pause / Step / Reset"]
        P1D["Bảng biến + output\nQuiz + tiến độ cục bộ"]
        P1A --> P1B --> P1C --> P1D
    end

    P1 --> G1{"Đạt MVP?\nUI chạy được + bài mẫu hoàn thành"}
    G1 --> P2

    subgraph P2["Giai đoạn 2: Mở rộng thuật toán"]
        P2A["Điều kiện và vòng lặp"]
        P2B["Tìm kiếm tuyến tính / nhị phân"]
        P2C["Sắp xếp nổi bọt / chọn / chèn"]
        P2D["Bài tổng, đếm, max/min, số nguyên tố"]
        P2A --> P2B --> P2C --> P2D
    end

    P2 --> G2{"Ổn định engine mô phỏng?\nThêm bài mới không sửa lõi"}
    G2 --> P3

    subgraph P3["Giai đoạn 3: Thực hành hệ điều hành và công cụ"]
        P3A["Mô phỏng desktop\nfile/folder/window/menu"]
        P3B["Bài tập copy, paste, rename, search"]
        P3C["Mô phỏng văn bản, bảng tính, trình chiếu cơ bản"]
        P3D["Chấm đúng/sai và reset thao tác"]
        P3A --> P3B --> P3C --> P3D
    end

    P3 --> G3{"Module thao tác an toàn?\nKhông ảnh hưởng hệ điều hành thật"}
    G3 --> P4

    subgraph P4["Giai đoạn 4: Thí nghiệm ảo khoa học máy tính"]
        P4A["Mô phỏng mạng máy tính\nmáy trạm, switch/router"]
        P4B["Gói tin và đường truyền"]
        P4C["Thay đổi tham số\nsố nút, kết nối, tốc độ"]
        P4D["Mô phỏng cấu trúc dữ liệu đơn giản nếu cần"]
        P4A --> P4B --> P4C --> P4D
    end

    P4 --> G4{"Thí nghiệm có tính tương tác?\nHọc sinh đổi tham số và quan sát kết quả"}
    G4 --> P5

    subgraph P5["Giai đoạn 5: Lập trình tương tác nâng cao"]
        P5A["Code giả C++ hoặc khối lệnh mô phỏng"]
        P5B["Chạy thử bằng engine nội bộ"]
        P5C["Bộ test input/output đơn giản"]
        P5D["So sánh code giả với flowchart"]
        P5A --> P5B --> P5C --> P5D
    end

    P5 --> DONE([Sản phẩm mở rộng hoàn chỉnh])
```

## Mục tiêu và đầu ra từng giai đoạn

| Giai đoạn | Mục tiêu chính | Đầu ra cần có | Điều kiện chuyển tiếp |
| --- | --- | --- | --- |
| 1. MVP nền tảng | Tạo khung ứng dụng Unity UI và vertical slice đầu tiên | Main scene, sidebar, lesson list, flowchart bài `Tính tổng hai số`, bảng biến, output, quiz, lưu tiến độ | Học sinh có thể chọn bài, chạy mô phỏng từng bước, làm quiz và xem kết quả |
| 2. Mở rộng thuật toán | Tăng khả năng mô phỏng từ tuyến tính sang điều kiện, vòng lặp và thuật toán cơ bản | Các bài tìm kiếm, sắp xếp, tổng/đếm/max-min, số nguyên tố | Thêm bài mới chủ yếu bằng dữ liệu, không cần sửa nhiều logic runtime |
| 3. Hệ điều hành và công cụ | Thêm các bài thao tác tin học cơ bản trong môi trường an toàn | Mô phỏng file/folder, window/menu, copy/paste/rename/search, văn bản/bảng tính/trình chiếu cơ bản | Mọi thao tác chỉ diễn ra trong mô phỏng và có phản hồi đúng/sai |
| 4. Thí nghiệm ảo | Mở rộng sang các mô phỏng khoa học máy tính trực quan | Mạng máy tính, gói tin, đường truyền, tham số thay đổi được, cấu trúc dữ liệu đơn giản nếu cần | Học sinh thay đổi tham số và quan sát kết quả rõ ràng |
| 5. Lập trình tương tác nâng cao | Cho học sinh thực hành code giả C++ và kiểm tra output | Code giả/khối lệnh, engine mô phỏng nội bộ, bộ test input-output, so sánh với flowchart | Có môi trường thực hành lập trình an toàn, không phụ thuộc compiler thật |

## Nguyên tắc triển khai

- Làm MVP trước, đảm bảo một bài học hoàn chỉnh chạy tốt trước khi thêm nhiều bài.
- Tách dữ liệu bài học khỏi code bằng ScriptableObject để dễ mở rộng nội dung.
- Mỗi module mới phải gắn vào khung UI hai vùng hiện có, tránh tạo luồng điều hướng riêng lẻ.
- Mỗi giai đoạn cần có test/kiểm tra thủ công tối thiểu trước khi chuyển sang giai đoạn tiếp theo.
- Các mô phỏng phải an toàn: không thao tác lên hệ điều hành thật, không cần compiler C++ trong MVP.

## Ngoài phạm vi MVP

- Biên dịch hoặc chạy C++ thật.
- Tài khoản học sinh/giáo viên và đồng bộ server.
- Công cụ tạo bài học đầy đủ cho giáo viên.
- Kéo thả flowchart tự do phức tạp.
- Game hóa nặng, bảng xếp hạng, huy hiệu hoặc hệ thống online.

## Tài liệu liên quan

- `docs/superpowers/specs/2026-07-17-unity-cpp-flowchart-mvp-design.md`
- `docs/superpowers/specs/2026-07-17-main-scene-manual-ui-prototype-design.md`
- `docs/superpowers/plans/2026-07-17-unity-cpp-flowchart-mvp-implementation.md`
