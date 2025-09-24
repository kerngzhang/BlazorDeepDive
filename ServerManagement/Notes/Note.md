[Github Demo]("https://github.com/frank-liu-toronto/BlazorDeepDive")

### @page "/servers" 指令确定组件是根组件
### 在C#语句中插入HTML`<text>&nbsp;</text>`
### 静态资源
1. 静态资源文件：wwwroot文件夹下

### 路由参数
1. `@page "/servers/{id}"` 
2. 用`[Parameter]`属性
3. 约束`@page "/servers/{id:int}"`

### 表单提交
普通提交
```html
<EditForm Model="server" FormName="formServer" OnValidSubmit="Submit">
        <DataAnnotationsValidator></DataAnnotationsValidator>
        <ValidationSummary></ValidationSummary>
        @* 隐藏字段 *@
        <InputNumber @bind-Value="server.ServerId" hidden></InputNumber>
        <div class="row mb-3">
            <div class="col-2">
                <label class="col-form-label">Name</label>
            </div>
            <div class="col-6">
                <InputText @bind-Value="server.Name"></InputText>
            </div>
            <div class="col">
                <ValidationMessage For="() =>server.Name"></ValidationMessage>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-2">
                <label class="col-form-label">City</label>
            </div>
            <div class="col-6">
                <InputText @bind-Value="server.City"></InputText>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-2">
                <label class="col-form-label">IsOnline</label>
            </div>
            <div class="col-6">
                <InputCheckbox @bind-Value="server.IsOnline" class="form-check-input"></InputCheckbox>
            </div>
        </div>
        <br/>
        <button class="btn btn-primary" type="submit">Update</button>
        &nbsp;
        <a href="/servers" class="btn btn-primary">Close</a>
    </EditForm>
```
```C#
    //在交互式的页面表单不需要指定SupplyParameterFromForm与表单名称
    [SupplyParameterFromForm(FormName = "formServer")]
    private Server? server{ get; set; }

    protected override void OnParametersSet()
    {
        // ??= : 服务器为空才检索仓库服务器
        server ??= ServerRepository.GetServerById(Id);
    }

    private void Submit()
    {
        if(server!=null)
        {
            ServerRepository.UpdateServer(server.ServerId, server);
        }
    }
```

### 点击删除事件时无法提交时需要使用表单来提交
```
<EditForm Model="server" FormName="@($"form-server-{server.ServerId}")" 
          OnValidSubmit="@(()=>Delete(server.ServerId))">
    <button type="submit" class="btn btn-primary" > Delete</button>
</EditForm>
```

### 交互性与动态
交互性：页面可以部分渲染称之为交互性
动态：通过鼠标或键盘操作后页面部分需要刷新

### 增强表单交互`Enhance`
```
<EditForm Model="server" Enhance="true" FormName="serverComponentForm" OnValidSubmit="ChangeServerStatus">
        <InputNumber @bind-Value="server.ServerId" hidden></InputNumber>
        <InputText @bind-Value="server.Name" hidden></InputText>
        <InputText @bind-Value="server.City" hidden></InputText>
        <InputCheckbox @bind-Value="server.IsOnline" hidden></InputCheckbox>
        <div data-name="@server.Name">
            @server.Name is in @server.City is @(server.IsOnline ? "online" : "offline")
        </div>
        <button type="submit" class="btn btn-primary">Turn on/off</button>
    </EditForm>
```

### 添加服务器交互
在program.cs文件中添加：
```C#
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
```
组件使用时指定交互,***推荐***
```HTML
<ServerComponent @rendermode="InteractiveServer"></ServerComponent>
```
或在父组件定义页面的交互
```
Server.razor

@rendermode InteractiveServer
```

或在子组件定义子组件及以下的组件的交互为服务器交互
```
ServerComponent.razor

@rendermode InteractiveServer
```

或者全局
```html
<body>
    <Routes  @rendermode="InteractiveServer"/>
    <script src="_framework/blazor.web.js"></script>
</body>
```

###交互性表单
不需要指定：
- [SupplyParameterFromForm(FormName = "formServer")]
- 表单名

### 通过KEY属性提升列表或表格渲染性能
```HTML
<li @key="server.ServerId">
    @server.Name in @server.City is  
    <span style="color:@(server.IsOnline ? "green" : "red")">
        @(server.IsOnline ? "online" : "offline")
    </span>
    &nbsp;
    <a href="/servers/@server.ServerId" class="btn btn-link">Edit</a>
    &nbsp;
    <EditForm Model="server" FormName="@($"form-server-{server.ServerId}")" 
                OnValidSubmit="@(()=>Delete(server.ServerId))">

        <button type="submit" class="btn btn-primary"> Delete</button>
    </EditForm>
</li>
```

### 通过虚拟批提升列表或表格渲染性能
条件：
1. 数量多
2. 高度一样
3. Foreach创建
4. 不用使用KEY属性
将Foreach改为`<Virtualize>`组件

```html
<ul>
    <Virtualize Items="this.servers" Context="server">
        <li >
            @server.Name in @server.City is
            <span style="color:@(server.IsOnline ? "green" : "red")">
                @(server.IsOnline ? "online" : "offline")
            </span>
            &nbsp;
            <a href="/servers/@server.ServerId" class="btn btn-link">Edit</a>
            &nbsp;
            <EditForm Model="server" FormName="@($"form-server-{server.ServerId}")"
                      OnValidSubmit="@(()=>Delete(server.ServerId))">

                <button type="submit" class="btn btn-primary"> Delete</button>
            </EditForm>
        </li>
    </Virtualize>
        
</ul>
```

### css文件隔离
创建新样式表，文件名为组件名.razor.css

### 级联参数
父组件：CascadingValue
子组件：CascadingParameter
级联参数不会穿越交互模式边界，如：SSR -> InteractiveServer

全局级连，跨边界，在program.cs中依赖注入
```C#
builder.Services.AddCascadingValue("SelectedCity",sp=>"ChangSha");
```

### 模板化组件：泛型
模板组件
```HTML
<div class="row mb-3">
    <div class="col-2">
        <label class="col-form-label">@Label</label>
    </div>
    <div class="col-6">
        @Control
    </div>
    <div class="col">
        @ValidationControl
    </div>
</div>

@code {
    [Parameter]public string? Label { get; set; }
    [Parameter]public RenderFragment? Control{ get; set; }
    [Parameter]public RenderFragment? ValidationControl{ get; set; }
}

<!--使用-->
<FieldComponent Label="Name 1">
            <Control>
                <InputText @bind-Value="server.Name"></InputText>
            </Control>
            <ValidationControl>
                <ValidationMessage For="() => server.Name"></ValidationMessage>
            </ValidationControl>
        </FieldComponent>
```

泛型模板
```
@typeparam TItem

@Header
@if(Items!=null && Items.Count>0 && Row !=null)
{
    <Virtualize Items="this.Items" Context="item">
        @Row(item)
    </Virtualize>
}
@Fotter
@code {
    [Parameter]
    public List<TItem> Items { get; set; } = new();

    [Parameter]
    public RenderFragment<TItem>? Row { get; set; }

    [Parameter]
    public RenderFragment? Header { get; set; }

    [Parameter]
    public RenderFragment? Fotter { get; set; }
}

<!--使用-->
<ul class="list-unstyled">
    <RepeaterComponent Items="this.servers">
        <Row Context="server">
            <ServerComponent Server="server"></ServerComponent>
        </Row>
    </RepeaterComponent>
</ul>
```

### 其它属性，附加属性
定义字典属性
```C#
[Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string,object>? OtherAttributes{ get; set; }
```
组件内部
```HTML
<div class="input-group mb-3"  @attributes=OtherAttributes>
</div>
```
父组件
```HTML
<SearchComponent @ref ="search" 
    SearchCallback="HandleSearchServer"
    style="width:300px;"
    data-my-attribute="my data">
</SearchComponent>
```

### 组件生命周期
首次渲染
- Construct
    - Instantiation
    - SetParameterAsync(Before setting parameter)
- Initialize
    - OnInitialized
- Receive Parameter
    - OnParameterSet
- Render
    - OnAfterRender
    - Dispose
- Destruct

更新

- 更新时组件己初始化
    - ShouldRender
    - SetParameterAsync(Before setting parameter)
- Receive Parameter
    - OnParameterSet
- Render
    - OnAfterRender

实现Dispopse

`@implements IDisposable`
```c#
public void Dispose()
{
}
```

### 避免多次初始化
建议初始化工作放在OnAfterRender中并通状态更改
```C#
private void OnAfterRender(bool firstRender)
{
    base.OnAfterRender(firstRender);
    if(firstRender)
    {
        //Init here
        if(string.IsNullOrWhiteSpace(SearchFilter))
            servers = ServerRepository.GetServersByCity(CityName??"ChangSha");
        else
            servers = ServerRepository.SearchServers(SearchFilter);

        StateHasChanged();
    }
}
```

### OnParameterSet
确定被修改的参数,及设置参数的时间
```C#
private override Task SetParameterAsync(ParameterView parameters)
{
    //确定哪些参数改变时才触发
    if(parameters.TryGetValue<string>("CityName",out var cityName))
    {
        if(cityName!=CityName)
        {
            base.SetParametersAsync(parameters);
        }
    }
    ...

    return Task.CompletedTask;
}

```

### 组件何时渲染
- 当组件首次创建时
- 当事件被触发时(UI事件，包括EventCallback)
- 当组件参数值发生变化时
- 当调用StateHasChange时

当渲染失败时，可以Debug查看Render事件触发的时机

### Server Interactive 线程安全
在Server Interactive中，如：Timer的事件，并不在主线程时，需要同步上下文
`base.InvokeAsync(StateHasChange)`不同线程强制同步上下文

定时刷新任务可以在基类中设置


### 导航日志`AVIGATIONlOCK TO PREVENT`
导航锁

需要在app.rador页面启用Routes的交互式
```HTML
<Routes @rendermode="InteractiveServer" />
```

在页面中设置
```HTML
@page "/servers/{id:int}"


@inject NavigationManager NavigationManager
@inject IJSRuntime JS

<NavigationLock 
    OnBeforeInternalNavigation="OnBeforeInternalNavigation"
    ConfirmExternalNavigation="true"></NavigationLock>
```
`OnBeforeInternalNavigation`程序内部跳转
`ConfirmExternalNavigation`外部跳转，或刷新页面
```C#
private async Task OnBeforeInternalNavigation(LocationChangingContext context)
{
    var isConfirmed = await JS.InvokeAsync<bool>("confirm", "Are you sure want to leave this page?");
    if(!isConfirmed)
    {
        context.PreventNavigation();
    }
}
```

### 可选参数
```
@page "/server/{id:int?}"
```

### 查询字符
```
/server/1?city=changsha&name=server1

[SupplyParameterFromQuery]
public string? City { get; set; }

if(server!=null && !string.IsNullOrWhiteSpace(City))
{
    server.City = City;
}
```

### Storage maintain states 本地存储保持信息
- Local Storage 持久保存，整个浏览器使用
ProtectedLocalStorage
- Session Storage 关闭后清除，只能被当前页面标签使用
ProtectedSessionStorage

### DI持久化
创建类实现存储,持久于单个会话
服务器交互时需要请注意数据隔离
WebAssembly可以为单例
```C#
public class ContainerStorage
{
    private Server _server = new Server();
    public Server GetServer() { return _server; }
    public void SetServer(Server server) { _server = server; }
}
```
注册DI
```C#
//隔离每个用户的数据，注册为Scoped
builder.Services.AddScoped<ContainerStorage>();
```


### 观察者模式在组件间保存状态
1. 创建观察者
```C#
    public class ObServer
    {
        protected Action? _listeners;

        public void AddStateChangeListeners(Action? listener)
        {
            if (listener != null)
            {
                _listeners += listener;
            }
        }

        public void RemoveStateChangeListeners(Action? listener)
        {
            if (listener != null)
            {
                _listeners -= listener;
            }
        }

        public void BroadcastStateChange()
        {
            _listeners?.Invoke();
        }
    }

    public class ChangShaOnlineServersStore:ObServer
    {
        private int _numServersOnline;

        public int GetNumberServersOnline() => _numServersOnline;

        public void SetNumberServersOnline(int value)
        {
            //设置后通知广播更新
            _numServersOnline = value;
            base.BroadcastStateChange();
        }
    }
```
2. DI注入
```C#

```
3. 在Server页面中初始化
```C#
protected override void OnAfterRender(bool firstRender)
{
    if(firstRender)
    {
        if (NavigationManager.Uri.Contains("back_from") && !string.IsNullOrWhiteSpace(cityName))
        {
            this._selectedCity = cityName;
            //需要重新渲染
            StateHasChanged();
        }

        var serversChangSha = ServerRepository.GetServersByCity("ChangSha");
        if(serversChangSha is not null)
        {
            var num = serversChangSha.Count(c=>c.IsOnline);
            ChangShaOnlineServersStore.SetNumberServersOnline(num);
        }
    }
}
```
4. 在Server组件中修改状态改变
```C#
private void SetServerStatus(bool status)
{
    if (Server is null) return;
    if(this.Server.IsOnline!=status)
    {
        if(Server.City.Equals("ChangSha",StringComparison.OrdinalIgnoreCase))
        {
            var num = ChangShaOnlineServersStore.GetNumberServersOnline();
            if(status)
            {
                ChangShaOnlineServersStore.SetNumberServersOnline(num + 1);
            }
            else if(num>0)
            {
                ChangShaOnlineServersStore.SetNumberServersOnline(num - 1);
            }
        }
        Server.IsOnline = status;
    }
      
}
```

5. 在City组件设置广播，由于该组件是由其它组件的变化而更新，注意通知更新
    - @implements IDisposable
    - 定阅广播
    - 在Dispose中移除定阅广播
```C#
protected override void OnAfterRender(bool firstRender)
{
    if(firstRender)
    {//首次触发
        numberServersOnline = ChangShaOnlineServersStore.GetNumberServersOnline();
        ChangShaOnlineServersStore.AddStateChangeListeners(OnServerStatusChange);
        StateHasChanged();
    }
}
private void OnServerStatusChange()
{
    numberServersOnline = ChangShaOnlineServersStore.GetNumberServersOnline();
    StateHasChanged();
}
```

### WebAssembly SessionStorage
1. 设置存储
```C#
 private async Task SetSessionStorage()
{
    await JS.InvokeVoidAsync("sessionStorage.setItem", "countkey", currentCount);
}
```
2. 获取存储，JS不能在服务器运行，需在render后设置,首次初始化会在服务器执行，但JS不能在服务器运行
```C#
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if(firstRender)
    {
        var value = await JS.InvokeAsync<int>("sessionStorage.getItem", "countkey");
        StateHasChanged();
    }
}
```

### WebAssembly DIStorage
参考服务器DI存储，使用Singleon注册
区别：
- 由于服务器有预渲染，需要在服务器与客户端都做DI服务注册


### WebAssembly HTTP CLIENT
安装包：Microsoft.Extensions.Http到Client与Server项目上，由于预渲染需要在服务器上运行
DI注册：
```C sharp
builder.Services.AddHttpClient("ServersApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:8008/api");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
```

创建仓储
```C SHARP
public class ServersApiRepository
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const string apiName = "ServersApi";

    public ServersApiRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<string>> GetServersAsync()
    {
        var http = _httpClientFactory.CreateClient(apiName);
        var response = await http.GetAsync("uri");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        if(!string.IsNullOrEmpty(content) && content !="null")
        {
            return JsonConvert.DeserializeObject<List<string>>(content) ?? new List<string>();
        }
        return new List<string>();  
    }
}
```

DI注册仓储
```C sharp
builder.Services.AddTransient<ServersApiRepository>();
```