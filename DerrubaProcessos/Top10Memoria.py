import importlib
import subprocess

def importar_e_instalar(nome_modulo):
    try:
        importlib.import_module(nome_modulo)
    except ImportError:
        subprocess.check_call(['pip', 'install', nome_modulo])

importar_e_instalar('psutil')

try:
    import psutil
except ImportError:
    exit(1)

processos = []

for proc in psutil.process_iter(['name', 'username', 'pid']):
    try:
        nome = proc.info['name']
        usuario_completo = proc.info.get('username')
        usuario = usuario_completo.split('\\')[-1] if usuario_completo else 'N/A'
        pid = proc.info['pid']
        memoria = proc.memory_info().rss  # Consumo de memoria em bytes
        processos.append((nome, usuario, pid, memoria))
    except (psutil.AccessDenied, psutil.ZombieProcess, psutil.NoSuchProcess):
        pass

processos_ordenados = sorted(processos, key=lambda x: x[3], reverse=True)[:10]

for processo in processos_ordenados:
    nome, usuario, pid, _ = processo  # Ignorando o consumo de memoria
    saida = f"{nome} - {usuario} - {pid}"
    print(saida)