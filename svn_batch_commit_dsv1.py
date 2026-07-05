
import os
import time
import hashlib
import subprocess
import xml.etree.ElementTree as ET
from tempfile import NamedTemporaryFile


# 要处理的目录路径 (默认: 当前目录) s_commit_dir
COMMIT_DIR = r"E:\Project_Plugins\sc\buypanzerhunter\Resources\buypanzerhunter"
# 缓存目录 s_cache_dir
CACHE_DIR = os.path.join(os.path.dirname(COMMIT_DIR), "cache")
os.makedirs(CACHE_DIR, exist_ok=True)

# 每批次提交的文件数量
i_batch_size = 5000


# 运行指定控制台命令
def subprocess_run(s_args, shell=True, b_add_nul=True, timeout=None):
    """
    @param s_args: 执行的命令
    @param shell: 是否通过 shell 执行命令
    @param b_add_nul: 是否添加 nul 使 pause 不暂停
    @param timeout: 命令执行超时则强制中断
    @return: 是否执行成功:True/False
        执行成功的对象：CompletedProcess/异常的提示
    """
    # 加上 < nul 可以在调用批处理时遇到 pause 不暂停
    if ("nul" not in s_args) and b_add_nul:
        s_args = f"{s_args} < nul"

    try:
        p_complete_process = subprocess.run(
            s_args,
            stdin=subprocess.PIPE,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            shell=shell,
            timeout=timeout
        )
        return True, p_complete_process
    except Exception as popen_error:
        s_error_msg = f"运行命令({s_args})失败-{popen_error}"
        return False, s_error_msg


# 解码字节串
def decode_bytes(c_bytes, s_decode="utf-8"):
    try:
        s_str = c_bytes.decode(s_decode)
    except Exception as decode_error:
        return f"解码字节串({c_bytes})失败-{decode_error}", str(c_bytes)
    return None, s_str


# 解码subprocess的输出
def decode_subprocess(p_complete_process, s_decode="utf-8"):
    s_out_prompt, s_stdout = decode_bytes(p_complete_process.stdout, s_decode=s_decode)
    if s_out_prompt:
        return f"解码标准输出失败 - {s_out_prompt}", None, None

    s_err_prompt, s_stderr = decode_bytes(p_complete_process.stderr, s_decode=s_decode)
    if s_err_prompt:
        return f"解码标准错误失败 - {s_err_prompt}", None, None

    return None, s_stdout, s_stderr


def batch_svn_commit(batch_size):
    """
    批量提交SVN工作副本中的更改，支持新增、修改和删除的文件
    
    Args:

        batch_size: 每批处理的文件数量，默认为2000
    """
    # 获取SVN状态
    print("正在获取SVN状态...")
    status_xml = get_svn_status_xml()
    if status_xml is None:
        print("获取SVN状态失败")
        return False
    
    # 解析SVN状态
    file_actions = parse_svn_status(status_xml)
    total_files = sum(len(files) for files in file_actions.values())
    
    if total_files == 0:
        print("没有需要处理的文件")
        return True
    
    print(f"总共需要处理 {total_files} 个文件")
    print(f"新增: {len(file_actions['add'])}，修改: {len(file_actions['modify'])}，删除: {len(file_actions['delete'])}")
    
    # 分批处理
    success = process_in_batches(file_actions, batch_size)
    
    if success:
        print("所有批次处理完成")
    else:
        print("处理过程中出现错误")
    
    return success

def get_svn_status_xml():
    """获取SVN状态的XML输出"""
    cmd = f'svn status "{COMMIT_DIR}" --xml'
    success, result = subprocess_run(cmd, b_add_nul=False)
    
    if not success:
        print(f"执行SVN状态命令失败: {result}")
        return None
    
    # 解码输出
    error, stdout, stderr = decode_subprocess(result)
    if error:
        print(f"解码SVN状态输出失败: {error}")
        return None
    
    if stderr and "不是工作副本" in stderr:
        print(f"目录 {COMMIT_DIR} 不是SVN工作副本")
        return None
    
    return stdout

def parse_svn_status(xml_content):
    """解析SVN状态XML，分类文件操作"""
    actions = {
        'add': [],      # 新增文件
        'modify': [],   # 修改文件
        'delete': []    # 删除文件
    }
    
    try:
        root = ET.fromstring(xml_content)
        for target in root.findall('target'):
            for entry in target.findall('entry'):
                path = entry.get('path')
                # 转换为绝对路径
                abs_path = os.path.abspath(os.path.join(COMMIT_DIR, path))
                
                wc_status = entry.find('wc-status')
                if wc_status is not None:
                    item_status = wc_status.get('item')
                    
                    if item_status == 'unversioned':
                        actions['add'].append(abs_path)
                    elif item_status == 'modified':
                        actions['modify'].append(abs_path)
                    elif item_status == 'missing':
                        actions['delete'].append(abs_path)
                    elif item_status == 'deleted':
                        actions['delete'].append(abs_path)
    except ET.ParseError as e:
        print(f"解析SVN状态XML失败: {e}")
    
    return actions


def process_in_batches(file_actions, batch_size):
    """分批处理文件操作"""
    # 合并所有操作到一个列表
    all_operations = []
    for action, files in file_actions.items():
        for file in files:
            all_operations.append((action, file))
    
    total_batches = (len(all_operations) + batch_size - 1) // batch_size
    batch_count = 0
    
    for i in range(0, len(all_operations), batch_size):
        batch_count += 1
        l_all_batch = all_operations[i:i+batch_size]
        print(f"处理批次 {batch_count}/{total_batches} ({len(l_all_batch)} 个文件)")
        
        # 处理当前批次
        if not process_batch(l_all_batch, batch_count):
            return False
    
    return True

def process_batch(l_all_batch, batch_num):
    """处理单个批次的文件"""
    # 根据时间戳随机hash文件名
    s_tmp_name = f"{batch_num:04d}_{hashlib.sha256(str(time.time()).encode()).hexdigest()}.txt"
    s_tmp_path = os.path.join(CACHE_DIR, s_tmp_name)
    # 创建临时文件保存文件列表
    with open(s_tmp_path, mode='w', encoding='gb2312') as temp_file:
        # 写入需要add的文件
        add_files = [f for action, f in l_all_batch if action == 'add']
        if add_files:
            temp_file.write("add_files:\n")
            for f in add_files:
                # 使用相对路径
                rel_path = os.path.relpath(f, COMMIT_DIR)
                temp_file.write(f"{rel_path}\n")
        
        # 写入需要delete的文件
        delete_files = [f for action, f in l_all_batch if action == 'delete']
        if delete_files:
            temp_file.write("delete_files:\n")
            for f in delete_files:
                rel_path = os.path.relpath(f, COMMIT_DIR)
                temp_file.write(f"{rel_path}\n")
        
        temp_file.flush()
        
        # 执行SVN操作
        if not execute_svn_operations(s_tmp_path, batch_num, l_all_batch):
            os.unlink(temp_file.name)
            return False
        
        os.unlink(temp_file.name)
    
    return True

def execute_svn_operations(batch_file, batch_num, l_all_batch):
    """执行SVN操作"""
    # 读取批处理文件
    with open(batch_file, 'r', encoding='gb2312') as f:
        s_content = f.read()
    
    l_content = s_content.strip("\n").split("\n")


    # 解析文件内容
    # 更正分割方式，按行解析，分别收集add、delete和modify文件
    l_add_files = []
    l_delete_files = []
    current_section = None
    for line in l_content:
        if line.strip() == "add_files:":
            current_section = "add"
            continue
        elif line.strip() == "delete_files:":
            current_section = "delete"
            continue

        elif not line.strip():
            continue
        if current_section == "add":
            l_add_files.append(line.strip())
        elif current_section == "delete":
            l_delete_files.append(line.strip())

    l_operations = []
    
    for s_file in l_add_files:
        l_operations.append(('add', s_file.strip()))

    for s_file in l_delete_files:
        l_operations.append(('delete', s_file.strip()))
    
    # 执行SVN命令
    for op_type, file_path in l_operations:
        if op_type == 'add':
            cmd = f'svn add "{os.path.join(COMMIT_DIR, file_path)}"'
        else:  # delete
            cmd = f'svn delete "{os.path.join(COMMIT_DIR, file_path)}"'
        
        success, result = subprocess_run(cmd, b_add_nul=False)
        if not success:
            print(f"执行SVN {op_type} 命令失败: {result}")
            error, stdout, stderr = decode_subprocess(result) if hasattr(result, 'stdout') else (None, None, str(result))
            if error:
                print(f"错误详情: {error}")
            if stderr:
                print(f"标准错误: {stderr}")
            return False
    
    # 提交更改
    l_commit_files = [os.path.join(COMMIT_DIR, file_path) for _, file_path in l_operations]
    l_commit_files += [f for action, f in l_all_batch if action == 'modify']  # 添加修改的文件
    
    if l_commit_files:

        # 根据时间戳随机hash文件名
        s_tmp_name = f"{batch_num:04d}_{hashlib.sha256(str(time.time()).encode()).hexdigest()}.txt"
        s_tmp_path = os.path.join(CACHE_DIR, s_tmp_name)
        # 创建提交列表文件
        with open(s_tmp_path, mode='w', encoding='gb2312') as commit_list:
            for s_file in l_commit_files:
                # 使用相对路径
                s_rel_path = os.path.relpath(s_file, COMMIT_DIR)
                commit_list.write(f"{s_rel_path}\n")
        
        # 切换执行路径 COMMIT_DIR
        s_current_dir = os.getcwd()
        os.chdir(COMMIT_DIR)
        # 执行提交
        cmd = f'svn commit -m "批量提交第 {batch_num} 批" --targets "{s_tmp_path}" "{COMMIT_DIR}"'
        success, result = subprocess_run(cmd, b_add_nul=False)
        
        os.unlink(s_tmp_name)
        # 切换回原目录
        os.chdir(s_current_dir)
        
        if not success:
            print(f"提交失败: {result}")
            error, stdout, stderr = decode_subprocess(result) if hasattr(result, 'stdout') else (None, None, str(result))
            if error:
                print(f"错误详情: {error}")
            if stderr:
                print(f"标准错误: {stderr}")
            return False

    return True

if __name__ == "__main__":

    if not os.path.isdir(COMMIT_DIR):
        print(f"错误: {COMMIT_DIR} 不是有效目录")
        exit(1)
    
    success = batch_svn_commit(i_batch_size)
    exit(0 if success else 1)
