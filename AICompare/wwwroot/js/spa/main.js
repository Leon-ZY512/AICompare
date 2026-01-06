// 统计数据SPA主入口文件

// 启动App
const startApp = () => {
  console.log('正在启动SPA应用...');
  
  // 获取挂载点
  const mountElement = document.getElementById('stats-app');
  if (!mountElement) {
    console.error('无法找到挂载点 #stats-app');
    return;
  }

  console.log('找到挂载点，初始化AppRun应用');
  
  try {
    // 确保app对象存在
    if (typeof apprun === 'undefined') {
      console.error('AppRun库未加载，请检查引用');
      mountElement.innerHTML = '<div class="alert alert-danger">AppRun库未加载，无法显示统计数据</div>';
      return;
    }
    
    // 手动创建app组件
    const app = apprun.app;
    
    // 定义状态
    const state = {
      models: 0,
      comparisons: 0,
      users: 0,
      ratings: 0,
      timestamp: null,
      loading: true,
      error: null
    };
    
    // 定义更新
    const update = {
      // 初始化
      'init': async (state) => {
        try {
          const response = await fetch('/api/api/stats');
          if (!response.ok) throw new Error('获取统计数据失败');
          const data = await response.json();
          return { ...state, ...data, loading: false, error: null };
        } catch (error) {
          console.error('获取统计数据错误:', error);
          return { ...state, loading: false, error: error.message };
        }
      },
      
      // 更新统计数据
      'update-stats': (state, data) => {
        return { ...state, ...data, loading: false, error: null };
      },
      
      // 出错
      'error': (state, errorMessage) => {
        return { ...state, error: errorMessage, loading: false };
      }
    };
    
    // 定义视图
    const view = (state) => {
      if (state.loading) {
        return `
          <div class="stats-container loading">
            <div class="spinner-border text-primary" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
          </div>
        `;
      }
      
      if (state.error) {
        return `
          <div class="stats-container error">
            <div class="alert alert-danger">
              <i class="bi bi-exclamation-triangle-fill me-2"></i>
              ${state.error}
            </div>
          </div>
        `;
      }
      
      return `
        <div class="stats-container">
          <div class="row g-4 text-center">
            <div class="col-lg-3 col-md-6">
              <div class="card h-100 border-0 shadow-sm">
                <div class="card-body p-4">
                  <h3 class="h1 text-primary mb-3 fw-bold counter" data-target="${state.models}">${state.models}</h3>
                  <p class="text-muted mb-0">AI Models</p>
                </div>
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="card h-100 border-0 shadow-sm">
                <div class="card-body p-4">
                  <h3 class="h1 text-primary mb-3 fw-bold counter" data-target="${state.comparisons}">${state.comparisons}</h3>
                  <p class="text-muted mb-0">Comparisons</p>
                </div>
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="card h-100 border-0 shadow-sm">
                <div class="card-body p-4">
                  <h3 class="h1 text-primary mb-3 fw-bold counter" data-target="${state.users}">${state.users}</h3>
                  <p class="text-muted mb-0">Users</p>
                </div>
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="card h-100 border-0 shadow-sm">
                <div class="card-body p-4">
                  <h3 class="h1 text-primary mb-3 fw-bold counter" data-target="${state.ratings}">${state.ratings}</h3>
                  <p class="text-muted mb-0">Ratings</p>
                </div>
              </div>
            </div>
          </div>
          <div class="text-center text-muted small mt-3">
            <span>Last updated: ${new Date(state.timestamp).toLocaleTimeString()}</span>
          </div>
        </div>
      `;
    };
    
    // 注册组件
    app.start(mountElement, state, view, update);
    
    // 初始化应用
    app.run('init');
    
    // 设置定时刷新 (每60秒)
    setInterval(() => {
      app.run('init');
    }, 60000);
    
    console.log('启动SignalR连接...');
    // 初始化SignalR连接
    initSignalR(app);
    
  } catch (err) {
    console.error('初始化应用失败:', err);
    mountElement.innerHTML = `<div class="alert alert-danger">初始化应用失败: ${err.message}</div>`;
  }
};

// SignalR连接
const initSignalR = (app) => {
  // 确保signalR对象存在
  if (typeof signalR === 'undefined') {
    console.error('SignalR库未加载，请检查引用');
    app.run('error', 'SignalR库未加载，无法获取实时更新');
    return;
  }
  
  try {
    console.log('正在构建SignalR连接...');
    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/statshub')
      .withAutomaticReconnect()
      .build();
    
    // 处理接收到的统计数据更新
    connection.on('ReceiveStatsUpdate', (data) => {
      console.log('收到实时统计数据:', data);
      app.run('update-stats', data);
    });
    
    // 开始连接
    console.log('尝试连接到SignalR Hub...');
    connection.start()
      .then(() => console.log('SignalR已连接'))
      .catch(err => {
        console.error('SignalR连接失败:', err);
        app.run('error', '实时更新连接失败');
      });
    
    // 保存连接到window对象以便之后使用
    window.statsHubConnection = connection;
    
  } catch (err) {
    console.error('初始化SignalR失败:', err);
    app.run('error', '初始化SignalR失败: ' + err.message);
  }
};

// 确保DOM加载完成后才启动应用
if (document.readyState === 'loading') {
  console.log('文档正在加载中，等待DOMContentLoaded事件...');
  document.addEventListener('DOMContentLoaded', startApp);
} else {
  console.log('文档已加载完成，立即启动应用');
  startApp();
} 