# WarehouseSystem 仓库管理系统

一个使用 **C# + WPF + SQLite** 开发的桌面端仓库管理系统，支持用户登录、权限控制、供应商管理、物品管理、仓库管理等功能。

---

## 功能特性

### 登录系统

- 支持 **管理员 / 员工** 两种角色
- 管理员可访问所有模块
- 员工仅能访问仓库管理模块
- 登录后自动跳转对应权限界面

### 用户管理（管理员）

- 添加用户
- 编辑用户
- 删除用户
- 设置用户角色（管理员 / 员工）

### 供应商管理

- 添加供应商
- 编辑供应商
- 删除供应商
- 查看供应商列表

### 物品管理

- 添加物品（名称、SKU、供应商ID、库存、位置）
- 编辑物品
- 删除物品
- 查看物品列表

### 仓库管理

- 查看库存
- 更新库存
- 物品位置管理

---

## 🏗️ 技术栈

| 技术                            | 用途        |
| ----------------------------- | --------- |
| **C# (.NET WPF)**             | UI 与业务逻辑  |
| **SQLite**                    | 本地数据库     |
| **MVVM + Repository 模式（简化版）** | 数据访问与结构管理 |
| **XAML**                      | UI 布局与样式  |

---

## 📁 项目结构

WarehouseSystem/ │ ├── Models/ # 数据模型（User, Supplier, Item） ├── Data/ # Repository 数据访问层 │ ├── UsersRepository.cs │ ├── SuppliersRepository.cs │ ├── ItemsRepository.cs │ └── DatabaseHelper.cs │ ├── Views/ # 所有窗口页面 │ ├── LoginWindow.xaml │ ├── MainWindow.xaml │ ├── SupplierWindow.xaml │ ├── ItemWindow.xaml │ ├── WarehouseWindow.xaml │ ├── AddSupplierWindow.xaml │ ├── EditSupplierWindow.xaml │ ├── AddItemWindow.xaml │ ├── EditItemWindow.xaml │ └── ... │ ├── App.xaml # 程序入口（启动 LoginWindow） └── README.md # 项目说明文件

代码

---

## 🗄️ 数据库结构（SQLite）

### Users 表

| 字段           | 类型      | 说明        |
| ------------ | ------- | --------- |
| Id           | INTEGER | 主键        |
| Username     | TEXT    | 用户名       |
| PasswordHash | TEXT    | 密码（明文或哈希） |
| Role         | TEXT    | 管理员 / 员工  |
| CreateTime   | TEXT    | 创建时间      |
| LastLogin    | TEXT    | 最后登录时间    |

### Suppliers 表

| 字段         | 类型      | 说明    |
| ---------- | ------- | ----- |
| Id         | INTEGER | 主键    |
| Name       | TEXT    | 供应商名称 |
| Contact    | TEXT    | 联系方式  |
| Address    | TEXT    | 地址    |
| CreateTime | TEXT    | 创建时间  |

### Items 表

| 字段         | 类型      | 说明    |
| ---------- | ------- | ----- |
| Id         | INTEGER | 主键    |
| Name       | TEXT    | 物品名称  |
| SKU        | TEXT    | 库存编号  |
| SupplierId | INTEGER | 供应商ID |
| Stock      | INTEGER | 库存数量  |
| Location   | TEXT    | 存放位置  |
| UpdateTime | TEXT    | 更新时间  |

---

## 启动方式

1. 克隆项目：
   
   ```bash
   git clone git@github.com:AleisterJung/WarehouseSystem.git
   打开解决方案：
   ```

代码
WarehouseSystem.sln
运行项目，系统会自动打开 登录窗口。

🔐 权限说明
角色    权限
管理员    用户管理、供应商管理、物品管理、仓库管理
员工    仅仓库管理
